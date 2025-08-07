using Notifications.Data.Relational.Enums;
using SadeceMotor.Shared.Interfaces;

namespace Notifications.Data.Relational.Entities;

public class NotificationCategory : IEntity
{
    public Guid NotificationCategoryId { get; protected set; }
    public NotificationModuleType ModuleType { get; protected set; }
    public string? Name { get; protected set; }
    public int Order { get; set; }
    
    public virtual ICollection<Notification> NotificationPermissions { get; protected set; }

    private NotificationCategory() {}

    public NotificationCategory(NotificationModuleType moduleType, string name, int order)
    {
        NotificationCategoryId = Guid.NewGuid();
        ModuleType = moduleType;
        Name = name;
        Order = order;
    }    
}