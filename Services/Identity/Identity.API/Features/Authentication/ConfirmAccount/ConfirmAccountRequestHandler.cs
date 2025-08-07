using Identity.API.Constants;
using Identity.Data.Relational.Entities;
using Identity.API.Exceptions;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Identity.API.Features.Authentication.ConfirmAccount;

public class ConfirmAccountRequestHandler(UserManager<Account> userManager, IBus bus) : IRequestHandler<ConfirmAccountRequest>
{
    public async Task Handle(ConfirmAccountRequest request, CancellationToken cancellationToken)
    {
        var account = await userManager.FindByEmailAsync(request.Email);
        if (account == null || account.DeletedUtc.HasValue)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        var confirmed = await userManager.IsEmailConfirmedAsync(account);
        if (confirmed)
        {
            throw new AccountAlreadyActivatedException(ErrorMessages.AccountAlreadyActivated);
        }

        var result = await userManager.ConfirmEmailAsync(account, request.Code);
        if (result.Errors.Any())
        {
            throw new IdentityResultException(result.Errors.Select(p => p.Description));
        }

        await bus.Publish(new SadeceMotor.Shared.Contracts.Identity.Accounts.AccountUpdatedEvent(account.Id), cancellationToken: cancellationToken);
    }
}