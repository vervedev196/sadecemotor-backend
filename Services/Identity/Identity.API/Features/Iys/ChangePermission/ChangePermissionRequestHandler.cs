using Identity.API.Constants;
using Identity.API.Exceptions;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.Accounts;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.CommunicationPermission;
using SadeceMotor.Shared.Enums;

namespace Identity.API.Features.Iys.ChangePermission;

public class ChangePermissionRequestHandler(IAccountRepository accountRepository, IBus bus): IRequestHandler<ChangePermissionRequest>
{
    public async Task Handle(ChangePermissionRequest request, CancellationToken cancellationToken)
    {
        var accountSpecification = new GetAccountByIdSpecification(request.AccountId);
        var account = accountRepository.Get(accountSpecification);

        if (account == null)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        if (request.Accepted)
        {
            Enum.TryParse<AccountType>(account.AccountType.ToString() ,out var accountType);
            await bus.Publish(new RegisterConsentEvent(CommunicationPermissionSourceType.Account, account.Id, accountType, account.Email,true, account.PhoneNumber,true), cancellationToken);
        }
        else
        {
            await bus.Publish(new UnRegisterConsentEvent(CommunicationPermissionSourceType.Account, account.Id, account.Email,false, account.PhoneNumber,false), cancellationToken);
        }
    }
}