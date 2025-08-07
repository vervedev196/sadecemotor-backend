using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Posts.GetComplainedPosts;

public class GetComplainedPostsRequest(int pageIndex, int pageSize): IRequest<PagedResponse<GetComplainedPostsResponse>>
{
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
}