using Identity.API.Constants;
using Identity.Data.Relational.Entities;
using Identity.API.Exceptions;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Identity;
using SadeceMotor.Shared.Contracts.CommunicationPermission;
using SadeceMotor.Shared.Enums;

namespace Identity.API.Features.Accounts.ConfirmPhoneNumber;

public class ConfirmPhoneNumberRequestHandler(UserManager<Account> userManager, IBus bus) : IRequestHandler<ConfirmPhoneNumberRequest>
{
    public async Task Handle(ConfirmPhoneNumberRequest request, CancellationToken cancellationToken)
    {
        var account = await userManager.FindByIdAsync(request.AccountId.ToString());
        if (account == null || account.DeletedUtc.HasValue)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        var confirmed = await userManager.IsPhoneNumberConfirmedAsync(account);
        if (confirmed)
        {
            throw new PhoneNumberAlreadyConfirmedException(ErrorMessages.PhoneNumberAlreadyConfirmed);
        }

        var result = await userManager.ChangePhoneNumberAsync(account, request.PhoneNumber, request.Code);
        if (result.Errors.Any())
        {
            throw new IdentityResultException(result.Errors.Select(p => p.Description));
        }
        
        // After PhoneNumber change Register IYS Consent Again
        Enum.TryParse<AccountType>(account.AccountType.ToString() ,out var accountType);
        await bus.Publish(new RegisterConsentEvent(CommunicationPermissionSourceType.Account, account.Id, accountType, account.Email,account.CommunicationPermissionDate != null, account.PhoneNumber,account.CommunicationPermissionDate != null), cancellationToken);
        
        await bus.Publish(new SadeceMotor.Shared.Contracts.Identity.Accounts.AccountUpdatedEvent(account.Id), cancellationToken: cancellationToken);
    }
}