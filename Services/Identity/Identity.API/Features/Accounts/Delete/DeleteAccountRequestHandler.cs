using Identity.API.Constants;
using Identity.Data.Relational.Entities;
using Identity.API.Exceptions;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.Accounts;
using LinqKit;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Identity;
using SadeceMotor.Shared.Contracts.CommunicationPermission;
using SadeceMotor.Shared.Enums;

namespace Identity.API.Features.Accounts.Delete;

public class DeleteAccountRequestHandler(UserManager<Account> userManager, IAccountRepository accountRepository, IAccountPackageRepository accountPackageRepository, IBus bus) : IRequestHandler<DeleteAccountRequest>
{
    public async Task Handle(DeleteAccountRequest request, CancellationToken cancellationToken)
    {
        var accountByIdSpecification = new GetAccountByIdSpecification(request.AccountId, "AccountPackages");
        var account = accountRepository.Get(accountByIdSpecification);
        if (account == null || account.DeletedUtc.HasValue)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        var logins = await userManager.GetLoginsAsync(account);
        foreach (var login in logins)
        {
            await userManager.RemoveLoginAsync(account, login.LoginProvider, login.ProviderKey);
        }
        
        account.Delete(request.DeletedBy, request.Reason);
        accountRepository.Update(account);

        account.AccountPackages?.ForEach(package =>
        {
            package.Delete(request.DeletedBy);
            accountPackageRepository.Update(package);
        });

        await accountRepository.SaveAsync(cancellationToken);

        await bus.Publish(new DeleteConsentEvent(CommunicationPermissionSourceType.Account, account.Id), cancellationToken);
        await bus.Publish(new SadeceMotor.Shared.Contracts.Identity.Accounts.AccountDeletedEvent(account.Id, request.DeletedBy), cancellationToken: cancellationToken);
    }
}