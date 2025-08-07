using ClassifiedAds.Data.ElasticSearch.Abstractions;
using ClassifiedAds.Data.ElasticSearch.Entities;
using Nest;

namespace ClassifiedAds.Data.ElasticSearch.Interfaces;

public interface IElasticFilterSlugRepository : IElasticGenericRepository<FilterSlug, string>
{
    Task<ISearchResponse<FilterSlug>> GetBySlug(string keyword, CancellationToken cancellationToken = default);
}