using Identity.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.AccountNotifications;

public sealed class GetAccountNotificationByAccountIdSpecification : BaseSpecification<AccountNotificationPermission>
{
    public GetAccountNotificationByAccountIdSpecification(Guid accountId, params string[] includes)
    {
        Criteria = permission => permission.AccountId == accountId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}