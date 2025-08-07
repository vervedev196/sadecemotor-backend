using MediatR;
using SadeceMotor.Shared.Models;
using Social.Data.ElasticSearch.Entities;
using Social.Data.ElasticSearch.Enums;

namespace Social.API.Features.Communities.GetCommunityFeed;

public class GetCommunityFeedRequest(Guid communityId, Guid accountId, string roleName, ElasticPostFilterType postType, ElasticCommunityFeedSortType sortType, int pageIndex = 1, int pageSize = 10)
    : IRequest<PagedResponse<GetCommunityFeedResponse>>
{
    public Guid CommunityId { get; } = communityId;
    public ElasticCommunityFeedSortType SortType { get; } = sortType;
    public ElasticPostFilterType PostType { get; } = postType;
    public Guid AccountId { get; } = accountId;
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
    public string Role { get; } = roleName;
}