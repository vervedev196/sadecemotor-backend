using MediatR;
using Newtonsoft.Json;

namespace Social.API.Features.Events.RemoveEventPost;

public class RemoveEventPostRequest(Guid accountId, Guid eventId, Guid eventPostId, string roleName) : IRequest
{
    public Guid AccountId { get; } = accountId;
    public Guid EventId { get; } = eventId;
    public Guid EventPostId { get; } = eventPostId;
    [JsonIgnore] public string? Role { get; set; } = roleName;
}