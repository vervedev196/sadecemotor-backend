using Identity.API.Constants;
using Identity.Data.Relational.Interfaces;
using Identity.API.Exceptions;
using Identity.Data.Relational.Specifications.BusinessAccounts;
using MassTransit;
using MediatR;

namespace Identity.API.Features.BusinessAccounts.SetStatus;

public class
    SetBusinessAccountStatusRequestHandler(IBusinessAccountRepository businessAccountRepository, IBus bus) : IRequestHandler<SetBusinessAccountStatusRequest>
{
    public async Task Handle(SetBusinessAccountStatusRequest request,
        CancellationToken cancellationToken)
    {
        var businessAccountSpecification = new GetBusinessAccountByAccountIdSpecification(request.AccountId);
        var businessAccount = businessAccountRepository.Get(businessAccountSpecification);

        if (businessAccount == null)
        {
            throw new BusinessAccountNotFoundException(ErrorMessages.BusinessAccountNotFound);
        }

        businessAccount.SetStatus(request.Status);
        businessAccountRepository.Update(businessAccount);
        await businessAccountRepository.SaveAsync(cancellationToken);
        
        await bus.Publish(new SadeceMotor.Shared.Contracts.Identity.Accounts.AccountUpdatedEvent(businessAccount.AccountId), cancellationToken: cancellationToken);
    }
}