using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.Accounts;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.Identity.Accounts;

namespace Identity.API.Features.Accounts.RefreshAccountsData;

public class RefreshAccountsDataRequest : IRequest
{
}

public class RefreshAccountsDataHandler(IAccountRepository accountRepository, IBus bus) : IRequestHandler<RefreshAccountsDataRequest>
{
    public async Task Handle(RefreshAccountsDataRequest request, CancellationToken cancellationToken)
    {
        var accountsSpecification = new GetAllAccountsSpecification();
        var accounts = accountRepository.GetAll(accountsSpecification);

        foreach (var account in accounts)
        {
            await bus.Publish(new AccountUpdatedEvent(account.Id), cancellationToken);
        }
    }
}