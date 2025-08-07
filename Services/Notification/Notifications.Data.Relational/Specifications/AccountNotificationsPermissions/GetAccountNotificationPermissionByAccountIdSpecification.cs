using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Notifications.Data.Relational.Specifications.AccountNotificationsPermissions;

public sealed class GetAccountNotificationPermissionByAccountIdSpecification : BaseSpecification<AccountNotificationPermission>
{
    public GetAccountNotificationPermissionByAccountIdSpecification(Guid accountId, params string[] includes)
    {
        Criteria = permission => permission.AccountId == accountId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    public GetAccountNotificationPermissionByAccountIdSpecification(Guid accountId, NotificationModuleType moduleType, params string[] includes)
    {
        Criteria = permission => permission.AccountId == accountId && permission.Notification.NotificationModuleType == moduleType;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    public GetAccountNotificationPermissionByAccountIdSpecification(Guid accountId, Guid notificationId, params string[] includes)
    {
        Criteria = permission => permission.AccountId == accountId && permission.NotificationId == notificationId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}