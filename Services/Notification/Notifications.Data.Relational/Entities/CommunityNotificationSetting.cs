using Notifications.Data.Relational.Enums;
using SadeceMotor.Shared.Interfaces;

namespace Notifications.Data.Relational.Entities;

public class CommunityNotificationSetting : IEntity
{
    public Guid CommunityNotificationSettingId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public Guid CommunityId { get; protected set; }
    public bool EmailNotification { get; protected set; }
    public bool PushNotification { get; protected set; }
    public CommunityNotificationType NotificationType { get; protected set; }
    
    private CommunityNotificationSetting() { }
    
    public CommunityNotificationSetting(Guid communityId, Guid accountId, bool emailNotification, bool pushNotification, CommunityNotificationType notificationType)
    {
        CommunityNotificationSettingId = Guid.NewGuid();
        AccountId = accountId;
        CommunityId = communityId;
        EmailNotification = emailNotification;
        PushNotification = pushNotification;
        NotificationType = notificationType;
    }
    
    public void Update(bool emailNotification, bool pushNotification, CommunityNotificationType notificationType)
    {
        EmailNotification = emailNotification;
        PushNotification = pushNotification;
        NotificationType = notificationType;
    }
}