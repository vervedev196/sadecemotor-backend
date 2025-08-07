using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Notifications.Data.Relational.Specifications.AccountNotifications;

public sealed class GetAccountNotificationByAccountIdSpecification : BaseSpecification<AccountNotification>
{
    public GetAccountNotificationByAccountIdSpecification(Guid accountId, int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = permission => permission.AccountId == accountId;

        ApplyPaging(pageIndex, pageSize);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    public GetAccountNotificationByAccountIdSpecification(Guid accountId, NotificationModuleType moduleType, int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = permission => permission.AccountId == accountId && permission.NotificationModule == moduleType;

        ApplyOrderByDescending(o => o.SentDate);
        ApplyPaging(pageIndex, pageSize);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}

public sealed class GetUnreadAccountNotificationByAccountIdSpecification : BaseSpecification<AccountNotification>
{
    public GetUnreadAccountNotificationByAccountIdSpecification(Guid accountId, NotificationModuleType moduleType, params string[] includes)
    {
        Criteria = notification => notification.AccountId == accountId && notification.NotificationModule == moduleType && !notification.IsRead;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}