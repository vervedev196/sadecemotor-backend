using MediatR;
using Newtonsoft.Json;

namespace Notifications.API.Features.AccountNotificationPermission.UpdateAllPermission;

public class UpdateAllNotificationPermissionRequest : IRequest
{
    [JsonIgnore]
    public Guid AccountId { get; set; }
    public bool Email { get; set; }
    public bool MobilePush { get; set; }
    [JsonIgnore]
    public string? ModifiedBy { get; set; }
}