using MediatR;
using Newtonsoft.Json;
using Notifications.Data.Relational.Enums;

namespace Notifications.API.Features.AccountNotification.Delete;

public class DeleteAccountNotificationRequest() : IRequest
{
    [JsonIgnore]
    public Guid AccountId { get; set; }
    public List<Guid> NotificationId { get; set; }
}