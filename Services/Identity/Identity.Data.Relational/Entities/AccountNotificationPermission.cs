using SadeceMotor.Shared.Interfaces;

namespace Identity.Data.Relational.Entities;

public class AccountNotificationPermission : IEntity
{
    public Guid AccountNotificationPermissionId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public Guid NotificationPermissionId { get; protected set; }
    public bool Email { get; protected set; }
    public bool Mobile { get; protected set; }

    public virtual Account Account { get; protected set; }
    public virtual NotificationPermission NotificationPermission { get; protected set; }
}