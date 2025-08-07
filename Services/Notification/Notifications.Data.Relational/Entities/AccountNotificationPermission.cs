using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Notifications.Data.Relational.Entities;

public class AccountNotificationPermission : Entity
{
    public Guid AccountNotificationPermissionId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public Guid NotificationId { get; protected set; }
    public bool Email { get; protected set; }
    public bool Mobile { get; protected set; }

    public virtual Notification Notification { get; protected set; }
    
    private AccountNotificationPermission() { }
    
    public AccountNotificationPermission(Guid accountId, Guid notificationPermissionId, bool email, bool mobile)
    {
        AccountNotificationPermissionId = Guid.NewGuid();
        AccountId = accountId;
        NotificationId = notificationPermissionId;
        Email = email;
        Mobile = mobile;
    }
    
    public void Update(bool email, bool mobile, string modifiedBy)
    {
        Email = email;
        Mobile = mobile;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
}