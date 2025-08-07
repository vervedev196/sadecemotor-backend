using MediatR;

namespace Social.API.Features.Posts.Dislikes;

public class DislikePostRequest(Guid accountId, Guid postId): IRequest
{
    public Guid AccountId { get; } = accountId;
    public Guid PostId { get; } = postId;
}