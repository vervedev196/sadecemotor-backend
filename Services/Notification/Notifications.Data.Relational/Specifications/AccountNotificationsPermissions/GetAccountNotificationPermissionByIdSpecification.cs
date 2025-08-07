using Notifications.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Notifications.Data.Relational.Specifications.AccountNotificationsPermissions;

public sealed class GetAccountNotificationPermissionByIdSpecification : BaseSpecification<AccountNotificationPermission>
{
    public GetAccountNotificationPermissionByIdSpecification(Guid accountNotificationPermissionId, params string[] includes)
    {
        Criteria = permission => permission.AccountNotificationPermissionId == accountNotificationPermissionId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}