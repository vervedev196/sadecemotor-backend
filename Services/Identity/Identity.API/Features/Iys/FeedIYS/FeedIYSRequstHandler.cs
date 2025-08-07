using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.AccountCommunicationPermissions;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.CommunicationPermission;
using SadeceMotor.Shared.Enums;

namespace Identity.API.Features.Iys.FeedIYS;

public class FeedIYSRequstHandler(IAccountCommunicationPermissionRepository permissionRepository, IBus bus) : IRequestHandler<FeedIYSRequest>
{
    public async Task Handle(FeedIYSRequest request, CancellationToken cancellationToken)
    {
        var permissions = permissionRepository.GetAll(new GetAccountCommunicationPermissionSpecification("Account"));

        foreach (var permission in permissions)
        {

            Enum.TryParse<AccountType>(permission.Account.AccountType.ToString() ,out var accountType);
            await bus.Publish(new RegisterConsentEvent(CommunicationPermissionSourceType.Account, permission.AccountId, accountType, permission.Email,permission.Account.CommunicationPermissionDate != null, permission.Phone,permission.Account.CommunicationPermissionDate != null), cancellationToken);
        }
    }
}