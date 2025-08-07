using MediatR;
using Newtonsoft.Json;
using Notifications.Data.Relational.Enums;

namespace Notifications.API.Features.CommunityNotificationSettings.Update;

public class UpdateCommunityNotificationSettingRequest : IRequest
{
    [JsonIgnore] public Guid AccountId { get; set; }
    [JsonIgnore] public Guid CommunityId { get; set; }
    public bool EmailNotification { get; set; }
    public bool PushNotification { get; set; }
    public CommunityNotificationType NotificationType { get; set; }
}