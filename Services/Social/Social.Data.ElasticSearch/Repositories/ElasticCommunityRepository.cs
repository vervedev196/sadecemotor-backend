using Microsoft.Extensions.Configuration;
using Nest;
using Social.Data.ElasticSearch.Abstractions;
using Social.Data.ElasticSearch.Constants;
using Social.Data.ElasticSearch.Entities;
using Social.Data.ElasticSearch.Enums;
using Social.Data.ElasticSearch.Interfaces;

namespace Social.Data.ElasticSearch.Repositories;

public class ElasticCommunityRepository(IConfiguration configuration)
    : ElasticGenericRepository<Community, Guid>(EntityConstants.Community, configuration), IElasticCommunityRepository
{
    public async Task<ISearchResponse<Community>> GetAll(ElasticCommunityListType communityListType, int pageIndex = 0,
        int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var sort = communityListType switch
        {
            ElasticCommunityListType.New => new SortDescriptor<Community>().Descending("created_at"),
            ElasticCommunityListType.Popular => new SortDescriptor<Community>().Descending("members_count"),
            ElasticCommunityListType.FromAtoZ => new SortDescriptor<Community>().Ascending("name.keyword"),
            ElasticCommunityListType.FromZtoA => new SortDescriptor<Community>().Descending("name.keyword"),
            _ => new SortDescriptor<Community>().Descending("created_at")
        };
        var response = await _elasticClient.SearchAsync<Community>(search => search
            .Index(_indexName)
            .From(pageIndex * pageSize)
            .Size(pageSize)
            .Sort(_ => sort)
            .Query(query => query.MatchAll()), cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<Community>> Search(string keyword, int pageIndex = 0, int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var response = await _elasticClient.SearchAsync<Community>(search => search
            .Index(_indexName)
            .From(pageIndex * pageSize)
            .Size(pageSize)
            .Query(query => query
                .MatchPhrasePrefix(match => match
                    .Field("name")
                    .Query(keyword))
            ), cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<Community>> Search(string keyword, ElasticCommunityListType communityListType,
        int pageIndex = 0, int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var sort = communityListType switch
        {
            ElasticCommunityListType.New => new SortDescriptor<Community>().Descending("created_at"),
            ElasticCommunityListType.Popular => new SortDescriptor<Community>().Descending("members_count"),
            ElasticCommunityListType.FromAtoZ => new SortDescriptor<Community>().Ascending("name.keyword"),
            ElasticCommunityListType.FromZtoA => new SortDescriptor<Community>().Descending("name.keyword"),
            _ => new SortDescriptor<Community>().Descending("created_at")
        };
        var response = await _elasticClient.SearchAsync<Community>(search => search
            .Index(_indexName)
            .From(pageIndex * pageSize)
            .Size(pageSize)
            .Sort(_ => sort)
            .Query(query => query
                .MatchPhrasePrefix(match => match
                    .Field("name")
                    .Query(keyword))
            ), cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<Community>> SearchByAccount(Guid accountId, string keyword, int pageIndex = 0,
        int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var response = await _elasticClient.SearchAsync<Community>(search => search
            .Index(_indexName)
            .From(pageIndex * pageSize)
            .Size(pageSize)
            .Query(query => query.Bool(descriptor =>
                descriptor.Must(
                    must => must.MatchPhrasePrefix(match => match.Field("name").Query(keyword)),
                    must => must.Nested(nested => nested
                        .Path("accounts")
                        .Query(nestedQuery =>
                            nestedQuery.Term(term => term.Field("accounts.account_id").Value(accountId.ToString())))
                    )
                )
                .MustNot(
                    mustNot => mustNot.Nested(nested => nested
                        .Path("accounts")
                        .Query(nestedQuery => nestedQuery.Term(term =>
                            term.Field("accounts.acceptance_status")
                                .Value((int)ElasticCommunityAcceptanceType.Rejected)))
                    )
                )
            )), cancellationToken);
        return response;
    }
}