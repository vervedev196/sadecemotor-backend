using Identity.API.Constants;
using Identity.Data.Relational.Entities;
using Identity.API.Events.Account.PhoneNumber;
using Identity.API.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Identity;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Accounts.RequestPhoneCode;

public class RequestPhoneCodeRequestHandler(UserManager<Account> userManager, IPublisher publisher) : IRequestHandler<RequestPhoneCodeRequest, Response<RequestPhoneCodeResponse>>
{
    public async Task<Response<RequestPhoneCodeResponse>> Handle(RequestPhoneCodeRequest requestCodeRequest, CancellationToken cancellationToken)
    {
        var account = await userManager.FindByIdAsync(requestCodeRequest.AccountId.ToString());
        if (account == null || account.DeletedUtc.HasValue)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        var token = await userManager.GenerateChangePhoneNumberTokenAsync(account, requestCodeRequest.PhoneNumber);
        account.PhoneNumberConfirmed = false;
        await userManager.UpdateAsync(account);
        await publisher.Publish(new SendPhoneNumberVerificationCodeEvent(account.FirstName, requestCodeRequest.PhoneNumber, token, account.Email));
        
        return new Response<RequestPhoneCodeResponse>(new RequestPhoneCodeResponse() { CodeTimeOut = 120, Code = "000000" });
    }
}