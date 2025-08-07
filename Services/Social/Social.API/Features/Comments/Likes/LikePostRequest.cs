using MediatR;

namespace Social.API.Features.Comments.Likes;

public class LikeCommentRequest(Guid accountId, Guid commentId) : IRequest
{
    public Guid AccountId { get; } = accountId;
    public Guid CommentId { get; } = commentId;
}