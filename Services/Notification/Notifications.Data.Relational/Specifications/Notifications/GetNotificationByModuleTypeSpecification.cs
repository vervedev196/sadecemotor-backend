using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Notifications.Data.Relational.Specifications.Notifications;

public sealed class GetNotificationByModuleTypeSpecification : BaseSpecification<Notification>
{
    public GetNotificationByModuleTypeSpecification(NotificationModuleType notificationModuleType, params string[] includes)
    {
        Criteria = permission => permission.NotificationModuleType == notificationModuleType;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}