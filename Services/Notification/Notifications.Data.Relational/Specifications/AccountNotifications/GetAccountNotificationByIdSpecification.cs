using Notifications.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Notifications.Data.Relational.Specifications.AccountNotifications;

public sealed class GetAccountNotificationByIdSpecification : BaseSpecification<AccountNotification>
{
    public GetAccountNotificationByIdSpecification(Guid accountId, List<Guid> notificationIds,
        params string[] includes)
    {
        Criteria = permission => permission.AccountId == accountId && notificationIds.Contains(permission.AccountNotificationId);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}