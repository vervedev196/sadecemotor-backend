using Identity.API.Constants;
using Identity.API.Exceptions;
using Identity.Data.Relational.Enums;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.BusinessAccounts;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.Identity.Accounts;

namespace Identity.API.Features.BusinessAccounts.Approve;

public class ApproveBusinessAccountRequestHandler(IBusinessAccountRepository businessAccountRepository, IBus bus) : IRequestHandler<ApproveBusinessAccountRequest>
{
    public async Task Handle(ApproveBusinessAccountRequest request, CancellationToken cancellationToken)
    {
        var getBusinessAccountByAccountIdSpecification = new GetBusinessAccountByAccountIdSpecification(request.AccountId);
        var businessAccount = businessAccountRepository.Get(getBusinessAccountByAccountIdSpecification);
        if (businessAccount == null)
        {
            throw new BusinessAccountNotFoundException(ErrorMessages.BusinessAccountNotFound);
        }

        businessAccount.SetStatus(BusinessAccountStatus.Active);
        businessAccountRepository.Update(businessAccount);
        await businessAccountRepository.SaveAsync(cancellationToken);
        
        await bus.Publish(new AccountUpdatedEvent(businessAccount.AccountId), cancellationToken: cancellationToken);
    }
}