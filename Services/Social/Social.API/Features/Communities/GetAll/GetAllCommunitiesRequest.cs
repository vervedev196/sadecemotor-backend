using MediatR;
using SadeceMotor.Shared.Models;
using Social.Data.Relational.Enums;

namespace Social.API.Features.Communities.GetAll;

public class GetAllCommunitiesRequest(Guid accountId, CommunityListType communityListType = CommunityListType.New, int pageIndex = 1, int pageSize = 14)
    : IRequest<PagedResponse<GetAllCommunitiesResponse>>
{
    public Guid AccountId { get; } = accountId;
    public CommunityListType CommunityListType { get; } = communityListType;
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
}