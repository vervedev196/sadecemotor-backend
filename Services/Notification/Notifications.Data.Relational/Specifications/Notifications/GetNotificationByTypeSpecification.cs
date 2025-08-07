using Notifications.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Enums;

namespace Notifications.Data.Relational.Specifications.Notifications;

public sealed class GetNotificationByTypeSpecification : BaseSpecification<Notification>
{
    public GetNotificationByTypeSpecification(NotificationType notificationType, params string[] includes)
    {
        Criteria = permission => permission.NotificationType == notificationType;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}