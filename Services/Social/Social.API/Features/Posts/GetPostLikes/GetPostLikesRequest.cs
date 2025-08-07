using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Posts.GetPostLikes;

public class GetPostLikesRequest(Guid accountId, Guid postId, int pageIndex, int pageSize)
    : IRequest<PagedResponse<GetPostLikesResponse>>
{
    public Guid AccountId { get; } = accountId;
    public Guid PostId { get; } = postId;
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
}