using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Communities.GetAllMembers;

public class GetAllCommunityMembersRequest(Guid accountId, Guid communityId, int pageIndex = 1, int pageSize = 100) : IRequest<PagedResponse<GetAllCommunityMembersResponse>>
{
    public Guid AccountId { get; } = accountId;
    public Guid CommunityId { get; } = communityId;
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
}