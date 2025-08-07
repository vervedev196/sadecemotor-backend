using MediatR;
using Newtonsoft.Json;

namespace Notifications.API.Features.AccountNotificationPermission.UpdatePermission;

public class UpdateNotificationPermissionRequest : IRequest
{
    [JsonIgnore]
    public Guid AccountId { get; set; }
    public Guid AccountNotificationPermissionId { get; set; }
    public bool Email { get; set; }
    public bool MobilePush { get; set; }
    [JsonIgnore]
    public string? ModifiedBy { get; set; }
}