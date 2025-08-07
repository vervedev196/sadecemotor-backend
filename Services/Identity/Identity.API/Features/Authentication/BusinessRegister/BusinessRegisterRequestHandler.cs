using System.Globalization;
using Identity.API.Constants;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Interfaces;
using Identity.API.Exceptions;
using Identity.Data.Relational.Specifications.Accounts;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Identity;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Services;

namespace Identity.API.Features.Authentication.BusinessRegister;

public class BusinessRegisterRequestHandler(UserManager<Account> userManager, IBusinessAccountRepository businessAccountRepository, IAccountRepository accountRepository, IBus bus, 
    IGoogleReCaptchaService googleReCaptchaService) : IRequestHandler<BusinessRegisterRequest, SadeceMotor.Shared.Models.Response<BusinessRegisterResponse>>
{
    public async Task<SadeceMotor.Shared.Models.Response<BusinessRegisterResponse>> Handle(BusinessRegisterRequest request, CancellationToken cancellationToken)
    {
        await googleReCaptchaService.GoogleReCaptchaCheck(request.ReCaptchaToken, "business_register", 0.5);

        var check = accountRepository.Get(
            new GetAccountByEmailAndPhoneNumberAccountSpecification(request.Email, request.Phone,true));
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
            AccountType = AccountType.Business,
            Gender = request.Gender,
            AgreementDate = DateTime.UtcNow,
            CommunicationPermissionDate = request.CommunicationPermission == true ? DateTime.UtcNow : (DateTime?)null
        };

        var result = await userManager.CreateAsync(account);

        if (result.Errors.Any())
        {
            throw new IdentityResultException(result.Errors.Select(p => p.Description));
        }
        
        await userManager.AddToRoleAsync(account, "USER");
        
        var businessAccount = new BusinessAccount(
            account.Id,
            request.BusinessName,
            request.Phone,
            request.Email,
            request.BusinessAddress,
            request.BusinessType,
            request.TaxAdministration,
            request.TaxNumber,
            request.IdentityNumber
        );

        businessAccountRepository.Add(businessAccount);
        await businessAccountRepository.SaveAsync(cancellationToken);
        await bus.Publish(new SadeceMotor.Shared.Contracts.Identity.Accounts.AccountCreatedEvent(account.Id, account.Email, account.FirstName, account.LastName, account.PhoneNumber), cancellationToken: cancellationToken);

        return new SadeceMotor.Shared.Models.Response<BusinessRegisterResponse>(new BusinessRegisterResponse()
        {
            AccountId = account.Id
        });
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
            return input;

        CultureInfo cultureInfo = new CultureInfo("tr-TR");
        return char.ToUpper(input[0], cultureInfo) + input.Substring(1);
    }
}