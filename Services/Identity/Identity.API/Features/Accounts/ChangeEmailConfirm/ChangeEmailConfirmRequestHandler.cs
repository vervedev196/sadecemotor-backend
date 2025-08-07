using System.Text;
using Identity.API.Constants;
using Identity.API.Exceptions;
using Identity.Data.Relational.Entities;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Distributed;
using SadeceMotor.Shared.Contracts.CommunicationPermission;
using SadeceMotor.Shared.Enums;

namespace Identity.API.Features.Accounts.ChangeEmailConfirmConfirm;

public class ChangeEmailConfirmRequestHandler(UserManager<Account> userManager, IDistributedCache cache, IBus bus) : IRequestHandler<ChangeEmailConfirmRequest>
{
    public async Task Handle(ChangeEmailConfirmRequest request, CancellationToken cancellationToken)
    {
        var account = await userManager.FindByIdAsync(request.AccountId.ToString());

        if (account == null || account.DeletedUtc.HasValue)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }
        var tokenBytes = await cache.GetAsync($"change-email-gt-{account.Id.ToString()}", cancellationToken);
        var otpBytes = await cache.GetAsync($"change-email-otp-{account.Id.ToString()}", cancellationToken);
        
        if(tokenBytes == null || otpBytes == null)
        {
            throw new TokenExpiredException(ErrorMessages.TokenExpired);
        }
        
        var token = Encoding.Default.GetString(tokenBytes);
        var otp = Encoding.Default.GetString(otpBytes);

        if (request.OtpCode != otp)
        {
            throw new TokenExpiredException(ErrorMessages.TokenExpired);
        }
        
        await userManager.ChangeEmailAsync(account, request.NewEmail, token);
                
        // After Email change Register IYS Consent Again
        Enum.TryParse<AccountType>(account.AccountType.ToString() ,out var accountType);
        await bus.Publish(new RegisterConsentEvent(CommunicationPermissionSourceType.Account, account.Id, accountType, account.Email,account.CommunicationPermissionDate != null, account.PhoneNumber,account.CommunicationPermissionDate != null), cancellationToken);
        
        await bus.Publish(new SadeceMotor.Shared.Contracts.Identity.Accounts.AccountUpdatedEvent(account.Id), cancellationToken: cancellationToken);
    }
}