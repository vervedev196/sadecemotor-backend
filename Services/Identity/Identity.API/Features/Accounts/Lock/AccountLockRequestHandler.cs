using Identity.API.Constants;
using Identity.Data.Relational.Entities;
using Identity.API.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Identity.API.Features.Accounts.Lock;

public class AccountLockRequestHandler(UserManager<Account> userManager) : IRequestHandler<AccountLockRequest>
{
    public async Task Handle(AccountLockRequest request, CancellationToken cancellationToken)
    {
        var account = await userManager.FindByIdAsync(request.AccountId.ToString());

        if (account == null || account.DeletedUtc.HasValue)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        await userManager.SetLockoutEnabledAsync(account, true);
        await userManager.SetLockoutEndDateAsync(account, request.EndDate);
    }
}