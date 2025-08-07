using MediatR;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SadeceMotor.Shared.Models;
using Social.Data.Relational.Enums;

namespace Social.API.Features.Communities.GetMyCommunities;

public class GetMyCommunitiesRequest(Guid accountId, CommunityListType communityListType = CommunityListType.New, bool includePending = false, int pageIndex = 1, int pageSize = 10)
    : IRequest<PagedResponse<GetMyCommunitiesResponse>>
{
    public Guid AccountId { get; } = accountId;
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
    public bool IncludePending { get; } = includePending;

    [JsonConverter(typeof(StringEnumConverter))]
    public CommunityListType CommunityListType { get; } = communityListType;
}