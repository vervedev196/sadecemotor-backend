using ClassifiedAds.Data.ElasticSearch.Abstractions;
using ClassifiedAds.Data.ElasticSearch.Constants;
using ClassifiedAds.Data.ElasticSearch.Entities;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using Microsoft.Extensions.Configuration;
using Nest;

namespace ClassifiedAds.Data.ElasticSearch.Repositories;

public class ElasticFilterSlugRepository(IConfiguration configuration) : ElasticGenericRepository<FilterSlug, string>(EntityConstants.ClassifiedAdFilterSlug, configuration), IElasticFilterSlugRepository
{
    public async Task<ISearchResponse<FilterSlug>> GetBySlug(string keyword, CancellationToken cancellationToken = default)
    {
        var response = await _elasticClient.SearchAsync<FilterSlug>(search => search
                .Index(_indexName)
                .Query(query => query
                    .Term(term => term.Field("slug").Value(keyword))
                )
            , cancellationToken);
        return response;
    }
}