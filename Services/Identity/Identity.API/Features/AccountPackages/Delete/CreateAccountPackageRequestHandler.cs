using Identity.API.Constants;
using Identity.Data.Relational.Interfaces;
using Identity.API.Exceptions;
using Identity.Data.Relational.Specifications.AccountPackages;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.Identity.Accounts;

namespace Identity.API.Features.AccountPackages.Delete;

public class CreateAccountPackageRequestHandler(IAccountPackageRepository accountPackageRepository, IBus bus) : IRequestHandler<DeleteAccountPackageRequest>
{
    public async Task Handle(DeleteAccountPackageRequest request,
        CancellationToken cancellationToken)
    {
        var accountPackageSpecification = new GetAccountPackageByAccountIdSpecification(request.AccountId, request.AccountPackageId);
        var accountPackage = accountPackageRepository.Get(accountPackageSpecification);

        if (accountPackage == null)
        {
            throw new AccountPackageNotFoundException(ErrorMessages.AccountPackageNotFound);
        }

        if (accountPackage.StartDate.HasValue)
        {
            throw new ActivatedAccountPackageCanNotDeleteException(ErrorMessages.ActivatedAccountPackageCanNotDelete);
        }
        
        accountPackageRepository.Remove(accountPackage);
        await accountPackageRepository.SaveAsync(cancellationToken);
        
        await bus.Publish(new AccountUpdatedEvent(request.AccountId), cancellationToken: cancellationToken);
    }
}