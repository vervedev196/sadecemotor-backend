using SadeceMotor.Shared.Interfaces;

namespace Identity.Data.Relational.Entities;

public class NotificationPermission : IEntity
{
    public Guid NotificationPermissionId { get; protected set; }
    public Guid NotificationCategoryId { get; protected set; }
    public string Name { get; protected set; }
    
    public virtual ICollection<AccountNotificationPermission> AccountPermissions { get; protected set; }
    public virtual NotificationCategory NotificationCategory { get; protected set; }
}