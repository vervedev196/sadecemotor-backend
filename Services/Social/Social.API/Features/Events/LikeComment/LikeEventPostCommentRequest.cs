using MediatR;

namespace Social.API.Features.Events.LikeComment;

public class LikeEventPostCommentRequest(Guid accountId, Guid eventId, Guid eventPostId, Guid commentId) : IRequest
{
    public Guid AccountId { get; } = accountId;
    public Guid EventId { get; } = eventId;
    public Guid EventPostId { get; } = eventPostId;
    public Guid CommentId { get; } = commentId;
}