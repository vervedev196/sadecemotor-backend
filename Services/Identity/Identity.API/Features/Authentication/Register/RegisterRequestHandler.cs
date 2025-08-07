using System.Globalization;
using Identity.API.Constants;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Identity;
using Identity.API.Events.Account.Register;
using Identity.API.Exceptions;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.Accounts;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Identity;
using SadeceMotor.Shared.Contracts.CommunicationPermission;
using SadeceMotor.Shared.Contracts.LoginCodes;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Services;

namespace Identity.API.Features.Authentication.Register;

public class RegisterRequestHandler(
    ILogger<RegisterRequestHandler> logger,
    UserManager<Account> userManager,
    IAccountRepository accountRepository,
    IPublisher publisher,
    IBus bus,
    IGoogleReCaptchaService googleReCaptchaService)
    : IRequestHandler<RegisterRequest, SadeceMotor.Shared.Models.Response<RegisterResponse>>
{
    public async Task<SadeceMotor.Shared.Models.Response<RegisterResponse>> Handle(RegisterRequest request, CancellationToken cancellationToken)
    {
        await googleReCaptchaService.GoogleReCaptchaCheck(request.ReCaptchaToken, "register", 0.5);

        
        var check = accountRepository.Get(new GetAccountByEmailAndPhoneNumberAccountSpecification(request.Email, request.Phone,true));
        if (check != null)
        {
            throw new AccountAlreadyExistException(ErrorMessages.AccountAlreadyExist);
        }
        
        var userName = GenerateUserName(request.Email);

        var account = new Account
        {
            Email = request.Email,
            PhoneNumber = request.Phone,
            FirstName = FirstLetterToUpper(request.FirstName),
            LastName = FirstLetterToUpper(request.LastName),
            UserName = userName,
            AccountType = AccountType.Personal,
            Gender = request.Gender,
            AgreementDate = DateTime.UtcNow,
            CommunicationPermissionDate = request.CommunicationPermission == true ? DateTime.UtcNow : null,
            BirthDate = request.BirthDate
        };

        var result = await userManager.CreateAsync(account);

        if (result.Errors.Any())
        {
            throw new IdentityResultException(result.Errors.Select(p => p.Description));
        }

        await userManager.AddToRoleAsync(account, "USER");

        var token = await userManager.GenerateUserTokenAsync(account, CustomIdentityConstants.OtpPasswordLessLoginProvider, CustomIdentityConstants.OtpPasswordLessLoginPurpose);
        
        await publisher.Publish(new AccountCreatedEvent(account.Id), cancellationToken);
        await bus.Publish(new SadeceMotor.Shared.Contracts.Identity.Accounts.AccountCreatedEvent(account.Id, account.Email, account.FirstName, account.LastName, account.PhoneNumber),
            cancellationToken: cancellationToken);
        
        await bus.Publish(new LoginCodeRequested(account.PhoneNumber, account.FirstName, token), cancellationToken);
        var response = new SadeceMotor.Shared.Models.Response<RegisterResponse>(new RegisterResponse(){ AccountId = account.Id, CodeTimeOut = 120});
        return response;
    }

    private string GenerateUserName(string email)
    {
        var userName = email.ClearForUserName();
        userName = $"{userName}{Random.Shared.Next(0, 9999)}";
        var account = userManager.Users.Any(p => p.UserName == userName);
        return account ? GenerateUserName(email) : userName;
    }
    
    
    public static string FirstLetterToUpper(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input;
        }

        var cultureInfo = new CultureInfo("tr-TR");
        return char.ToUpper(input[0], cultureInfo) + input.Substring(1);
    }
}