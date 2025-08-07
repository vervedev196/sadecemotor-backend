using MediatR;

namespace Social.API.Features.Posts.Likes;

public class LikePostRequest(Guid accountId, Guid postId) : IRequest
{
    public Guid AccountId { get; } = accountId;
    public Guid PostId { get; } = postId;
}