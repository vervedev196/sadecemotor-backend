using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.Accounts;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.Identity.Accounts;

namespace Identity.API.Features.Accounts.FeedAccountElasticSearchData;

public class FeedAccountElasticSearchDataRequestHandler(IAccountRepository accountRepository, IBus bus) : IRequestHandler<FeedAccountElasticSearchDataRequest>
{
    public async Task Handle(FeedAccountElasticSearchDataRequest request, CancellationToken cancellationToken)
    {
        var accountsSpecification = new GetAllAccountsSpecification();
        var accounts = accountRepository.GetAll(accountsSpecification);
        
        var accountIds = accounts.Select(account => account.Id).ToList();

        foreach(var accountId in accountIds)
        {
            await bus.Publish(new AccountUpdatedEvent(accountId), cancellationToken);
        }   
    }
}