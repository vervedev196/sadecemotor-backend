using Identity.Data.ElasticSearch.Abstractions;
using Identity.Data.ElasticSearch.Constants;
using Identity.Data.ElasticSearch.Entities;
using Identity.Data.ElasticSearch.Interfaces;
using Microsoft.Extensions.Configuration;
using Nest;

namespace Identity.Data.ElasticSearch.Repositories;

public class ElasticBusinessAccountRepository(IConfiguration configuration): ElasticGenericRepository<BusinessAccount, Guid>(EntityConstants.BusinessAccount, configuration), IElasticBusinessAccountRepository
{
    public async Task<ISearchResponse<BusinessAccount>> Search(string keyword, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var from = pageIndex * pageSize;
        keyword = $"*{keyword}*";

        return await _elasticClient.SearchAsync<BusinessAccount>(search => search
                .Index(_indexName)
                .From(from)
                .Size(pageSize)
                .Query(query => query
                    .Bool(b => b
                        .Should(
                            sn => sn.Wildcard(wc => wc.Field("name").Value(keyword)),
                            sfn => sfn.Wildcard(wc => wc.Field("first_name").Value(keyword)),
                            sln => sln.Wildcard(wc => wc.Field("last_name").Value(keyword)),
                            sct => sct.Wildcard(wc => wc.Field("commercial_title").Value(keyword))
                        )
                    )
                ), cancellationToken);
    }
}