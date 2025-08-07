using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;
using Social.Data.Relational.Enums;

namespace Social.API.Features.Communities.Recommended;

public class RecommendedCommunityRequest(Guid accountId, Guid? communityId, CommunityListType communityListType, int pageIndex = 1, int pageSize = 10) : IRequest<PagedResponse<RecommendedCommunityResponse>>
{
    [JsonIgnore] public Guid AccountId { get; } = accountId;
    [JsonIgnore] public Guid? CommunityId { get; } = communityId;
    public CommunityListType CommunityListType { get; } = communityListType;
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
}