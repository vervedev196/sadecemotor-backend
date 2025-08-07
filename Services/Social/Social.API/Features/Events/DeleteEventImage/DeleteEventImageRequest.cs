using MediatR;
using Newtonsoft.Json;

namespace Social.API.Features.Events.DeleteEventImage;

public class DeleteEventImageRequest(Guid accountId, Guid eventId, string roleName) : IRequest
{
    public Guid AccountId { get; } = accountId;
    public Guid EventId { get; } = eventId;
    [JsonIgnore] public string? Role { get; set; } = roleName;
}