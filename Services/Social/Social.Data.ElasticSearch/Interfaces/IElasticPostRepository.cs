using Nest;
using Social.Data.ElasticSearch.Abstractions;
using Social.Data.ElasticSearch.Entities;
using Social.Data.ElasticSearch.Enums;

namespace Social.Data.ElasticSearch.Interfaces;

public interface IElasticPostRepository : IElasticGenericRepository<Post, Guid>
{
    Task<ISearchResponse<Post>> Search(string keyword, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<ISearchResponse<Post>> Search(string keyword, ElasticPostFilterType postType, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<ISearchResponse<Post>> GetFeed(ElasticPostFilterType? postType, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<ISearchResponse<Post>> GetFeedByFilter(string? keyword, ElasticPostFilterType? postType, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<ISearchResponse<Post>> GetFeedByAccountId(Guid accountId, ElasticProfileFeedFilterType? filterType, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);

    Task<ISearchResponse<Post>> GetPostsByCommunityId(Guid communityId, ElasticPostFilterType postType, ElasticCommunityFeedSortType sortType, int pageIndex = 0, int pageSize = 10,
        CancellationToken cancellationToken = default);

    Task<ISearchResponse<Post>> GetPostById(Guid postId, CancellationToken cancellationToken = default);
    Task<ISearchResponse<Post>> GetFeedByDate(DateTime dateTime, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<ISearchResponse<Post>> GetLikedPostsByDate(Guid accountId, DateTime dateTime, int pageSize = 10, CancellationToken cancellationToken = default);
}