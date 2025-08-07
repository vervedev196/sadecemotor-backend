using MediatR;
using Newtonsoft.Json;

namespace Social.API.Features.Events.RemoveEventComment;

public class RemoveEventCommentRequest(Guid accountId, Guid eventId, Guid eventPostId, Guid commentId, string roleName) : IRequest
{
    public Guid AccountId { get; } = accountId;
    public Guid EventId { get; } = eventId;
    public Guid EventPostId { get; } = eventPostId;
    public Guid CommentId { get; } = commentId;
    [JsonIgnore] public string? Role { get; set; } = roleName;
}