using Nest;
using Social.Data.ElasticSearch.Abstractions;
using Social.Data.ElasticSearch.Entities;
using Social.Data.ElasticSearch.Enums;

namespace Social.Data.ElasticSearch.Interfaces;

public interface IElasticCommunityRepository : IElasticGenericRepository<Community, Guid>
{
    Task<ISearchResponse<Community>> GetAll(ElasticCommunityListType communityListType, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<ISearchResponse<Community>> Search(string keyword, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<ISearchResponse<Community>> Search(string keyword, ElasticCommunityListType communityListType, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<ISearchResponse<Community>> SearchByAccount(Guid accountId, string keyword, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default);
}