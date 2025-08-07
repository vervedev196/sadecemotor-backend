using Identity.API.Constants;
using Identity.Data.Relational.Entities;
using Identity.API.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Identity.API.Features.Accounts.Unlock;

public class AccountUnlockRequestHandler(UserManager<Account> userManager) : IRequestHandler<AccountUnlockRequest>
{
    public async Task Handle(AccountUnlockRequest request, CancellationToken cancellationToken)
    {
        var account = await userManager.FindByIdAsync(request.AccountId.ToString());

        if (account == null || account.DeletedUtc.HasValue)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        await userManager.SetLockoutEnabledAsync(account, false);
        await userManager.SetLockoutEndDateAsync(account, null);
    }
}