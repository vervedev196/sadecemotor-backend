using SadeceMotor.Shared.Interfaces;

namespace Identity.Data.Relational.Entities;

public class NotificationCategory : IEntity
{
    public Guid NotificationCategoryId { get; protected set; }
    public string Name { get; protected set; }
    
    public virtual ICollection<NotificationPermission> NotificationPermissions { get; protected set; }
}