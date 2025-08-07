using Notifications.Data.Relational.Enums;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Interfaces;

namespace Notifications.Data.Relational.Entities;

public class Notification : IEntity
{
    public Guid NotificationId { get; protected set; }
    public Guid NotificationCategoryId { get; protected set; }
    public NotificationType NotificationType { get; protected set; }
    public NotificationModuleType NotificationModuleType { get; protected set; }
    public string? Name { get; protected set; }
    public string? PushText { get; protected set; }
    public string? EmailBody { get; protected set; }
    
    public virtual ICollection<AccountNotificationPermission> AccountPermissions { get; protected set; }
    public virtual NotificationCategory NotificationCategory { get; protected set; }
}