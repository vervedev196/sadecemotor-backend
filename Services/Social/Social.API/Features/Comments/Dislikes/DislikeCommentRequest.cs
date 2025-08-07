using MediatR;

namespace Social.API.Features.Comments.Dislikes;

public class DislikeCommentRequest(Guid accountId, Guid commentId): IRequest
{
    public Guid AccountId { get; } = accountId;
    public Guid CommentId { get; } = commentId;
}