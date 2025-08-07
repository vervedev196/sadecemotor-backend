using Identity.API.Constants;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Identity;
using Identity.API.Exceptions;
using Identity.Data.Relational.Enums;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.Accounts;
using Identity.Data.Relational.Specifications.BusinessAccounts;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Identity;
using SadeceMotor.Shared.Contracts.Emails;
using SadeceMotor.Shared.Contracts.LoginCodes;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Services;

namespace Identity.API.Features.Authentication.RequestCode;

public class RequestCodeRequestHandler(
    IBusinessAccountRepository businessAccountRepository,
    UserManager<Account> userManager,
    IAccountRepository accountRepository,
    IBus bus, IGoogleReCaptchaService googleReCaptchaService) : IRequestHandler<RequestCodeRequest, SadeceMotor.Shared.Models.Response<RequestCodeResponse>>
{
    public async Task<SadeceMotor.Shared.Models.Response<RequestCodeResponse>> Handle(RequestCodeRequest requestCodeRequest,
        CancellationToken cancellationToken)
    {

        await googleReCaptchaService.GoogleReCaptchaCheck(requestCodeRequest.ReCaptchaToken, "request_code", 0.0);


        var account = accountRepository.Get(new GetAccountByPhoneNumberSpecification(requestCodeRequest.PhoneNumber));
        
        if (account == null)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        if (requestCodeRequest.AccountType != null && account.AccountType != requestCodeRequest.AccountType)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        if (requestCodeRequest.AccountType == null && account.AccountType == AccountType.Business)
        {
            var businessAccountSpecification = new GetBusinessAccountByAccountIdSpecification(account.Id);
            var businessAccount = businessAccountRepository.Get(businessAccountSpecification);
            
            if(businessAccount == null)
            {
                throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
            }
            
            if (businessAccount.Status != BusinessAccountStatus.Active)
            {
                throw new BusinessAccountNotActivatedException(ErrorMessages.BusinessAccountNotActivated);
            }
        }

        var token = await userManager.GenerateUserTokenAsync(account,
            CustomIdentityConstants.OtpPasswordLessLoginProvider, CustomIdentityConstants.OtpPasswordLessLoginPurpose);
        
        await bus.Publish(new LoginCodeRequested(account.PhoneNumber, account.FirstName, token), cancellationToken);
        if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Production" && account.AccountType == AccountType.Business)
        {
            await bus.Publish(new EmailSendEvent("kerem@sadecemotor.com", account.FirstName, $"Kurumsal Hesap giriş token :{token}"), cancellationToken);
            await bus.Publish(new EmailSendEvent("huseyincan@sadecemotor.com", account.FirstName, $"Kurumsal Hesap giriş token:{token}"), cancellationToken);
            // await bus.Publish(new LoginCodeRequested("umran@sadecemotor.com", account.FirstName, token), cancellationToken);
        }

        var response = new SadeceMotor.Shared.Models.Response<RequestCodeResponse>(new RequestCodeResponse(120));
        return response;
    }
}