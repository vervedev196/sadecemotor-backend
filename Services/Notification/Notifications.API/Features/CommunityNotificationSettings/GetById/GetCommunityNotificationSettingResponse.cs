using Notifications.Data.Relational.Enums;

namespace Notifications.API.Features.CommunityNotificationSettings.GetById;

public class GetCommunityNotificationSettingResponse
{
    public Guid Id { get; set; }
    public bool EmailNotification { get; set; }
    public bool PushNotification { get; set; }
    public CommunityNotificationType NotificationType { get; set; }
}