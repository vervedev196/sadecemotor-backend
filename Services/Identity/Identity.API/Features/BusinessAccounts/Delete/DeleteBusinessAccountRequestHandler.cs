using Identity.API.Constants;
using Identity.API.Exceptions;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.BusinessAccounts;
using LinqKit;
using MassTransit;
using MediatR;

namespace Identity.API.Features.BusinessAccounts.Delete;

public class DeleteBusinessAccountRequestHandler(IAccountRepository accountRepository, IBusinessAccountRepository businessAccountRepository, IAccountPackageRepository accountPackageRepository, IBus bus) : IRequestHandler<DeleteBusinessAccountRequest>
{
    public async Task Handle(DeleteBusinessAccountRequest request, CancellationToken cancellationToken)
    {
        var getBusinessAccountByAccountIdSpecification = new GetBusinessAccountByAccountIdSpecification(request.AccountId, "Account.AccountPackages");
        var businessAccount = businessAccountRepository.Get(getBusinessAccountByAccountIdSpecification);

        if (businessAccount == null || businessAccount.DeletedUtc.HasValue)
        {
            throw new BusinessAccountNotFoundException(ErrorMessages.BusinessAccountNotFound);
        }

        businessAccount.Delete(request.DeletedBy);
        businessAccountRepository.Update(businessAccount);

        businessAccount.Account.Delete(request.DeletedBy, request.Reason);
        accountRepository.Update(businessAccount.Account);

        businessAccount.Account.AccountPackages?.ForEach(package =>
        {
            package.Delete(request.DeletedBy);
            accountPackageRepository.Update(package);
        });
        
        await accountRepository.SaveAsync(cancellationToken);

        await bus.Publish(new SadeceMotor.Shared.Contracts.Identity.Accounts.AccountDeletedEvent(businessAccount.AccountId, request.DeletedBy), cancellationToken: cancellationToken);
    }
}