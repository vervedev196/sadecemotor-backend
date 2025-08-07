using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Communities.GetComplainedCommunities;

public class GetComplainedCommunitiesRequest(Guid? communityId, int pageIndex, int pageSize) : IRequest<PagedResponse<GetComplainedCommunitiesResponse>>
{
    public Guid? CommunityId { get; } = communityId;
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
}