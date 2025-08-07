using Identity.Data.ElasticSearch.Abstractions;
using Identity.Data.ElasticSearch.Constants;
using Identity.Data.ElasticSearch.Entities;
using Identity.Data.ElasticSearch.Interfaces;
using Microsoft.Extensions.Configuration;
using Nest;

namespace Identity.Data.ElasticSearch.Repositories;

public class ElasticAccountRepository(IConfiguration configuration) : ElasticGenericRepository<Account, Guid>(EntityConstants.Account, configuration), IElasticAccountRepository
{
    public async Task<ISearchResponse<Account>> Search(string keyword, ElasticOrderType orderType, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var sortDescriptor = ApplySorting(orderType);
        var from = pageIndex * pageSize;
        keyword = $"*{keyword}*";

        return await _elasticClient.SearchAsync<Account>(search => search
            .Index(_indexName)
            .From(from)
            .Size(pageSize)
            .Sort(ss => sortDescriptor)
            .Query(query => query
                .Bool(b => b
                    .Should(
                        sfn => sfn.Wildcard(wc => wc.Field("first_name").Value(keyword)),
                        sln => sln.Wildcard(wc => wc.Field("last_name").Value(keyword)),
                        se => se.Wildcard(wc => wc.Field("email.keyword").Value(keyword))
                    )
                )
            ), cancellationToken);
    }

    public async Task<ISearchResponse<Account>> Search(string keyword, ElasticAccountType? accountType, ElasticAccountStatusType? accountStatus, ElasticGenderType? gender, List<ElasticAccountPackageType>? accountPackages, List<ElasticAcceleratePlace>? acceleratePackagesPlaces, DateTime? startDate, DateTime? endDate, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var mustQuery = new List<QueryContainer>();
        var mustNotQuery = new List<QueryContainer>();
        var descriptor = new QueryContainerDescriptor<Account>();

        if (!string.IsNullOrEmpty(keyword))
        {
            var likeKeyword = $"*{keyword}*";
            mustQuery.Add(descriptor
                .QueryString(qs => qs
                    .Query(likeKeyword)
                    .Fields(fields => fields
                        .Field(field => field.FirstName)
                        .Field(field => field.LastName)
                        .Field(field => field.Email.Suffix("keyword"))
                        .Field(field => field.UserName)
                    )
                    .DefaultOperator(Operator.Or)));
        }

        if (accountStatus.HasValue)
        {
            mustQuery.Add(descriptor.Term(term => term.Field(f => f.Status).Value(accountStatus.Value)));
        }

        if (gender.HasValue)
        {
            mustQuery.Add(descriptor.Term(term => term.Field(f => f.Gender).Value(gender.Value)));
        }

        if (startDate.HasValue)
        {
            startDate = startDate.Value.Date;
            mustQuery.Add(descriptor.DateRange(range => range.Field(field => field.CreatedUtc).GreaterThan(startDate)));
        }

        if (endDate.HasValue)
        {
            endDate = endDate.Value.Date.AddDays(1).AddSeconds(-1);
            mustQuery.Add(descriptor.DateRange(range => range.Field(field => field.CreatedUtc).LessThan(endDate)));
        }

        if (acceleratePackagesPlaces is { Count: > 0 })
        {
            mustQuery.Add(descriptor.Nested(n => n.Path("accelerate_packages").Query(q => q.Terms(t => t.Field("accelerate_packages.accelerate_place").Terms(acceleratePackagesPlaces)))));
        }
        else if (acceleratePackagesPlaces is { Count: 0 })
        {
            mustNotQuery.Add(descriptor.Nested(nested => nested.Path("accelerate_packages").Query(query => query.Exists(exists => exists.Field("accelerate_packages.accelerate_place")))));
        }

        if (accountPackages is { Count: > 0 })
        {
            mustQuery.Add(descriptor.Nested(nested => nested.Path("account_packages").Query(query => query.Terms(terms => terms.Field("account_packages.package_type").Terms(accountPackages)))));
        }
        else if (accountPackages is { Count: 0 })
        {
            mustNotQuery.Add(descriptor.Nested(nested => nested.Path("account_packages").Query(query => query.Exists(exists => exists.Field("account_packages.package_type")))));
        }

        if (accountType.HasValue)
        {
            mustQuery.Add(descriptor.Term(term => term.Field(f => f.AccountType).Value(accountType.Value)));
        }

        var from = pageIndex * pageSize;

        var response = await _elasticClient.SearchAsync<Account>(search => search
                .Index(_indexName)
                .Sort(s => s.Descending(d => d.CreatedUtc))
                .From(from)
                .Size(pageSize)
                .Query(q => q.Bool(b => b.Must(mustQuery.ToArray()).MustNot(mustNotQuery.ToArray())))
            , cancellationToken);

        return response;
    }

    private SortDescriptor<Account> ApplySorting(ElasticOrderType orderType)
    {
        var sortDescriptor = new SortDescriptor<Account>();
        sortDescriptor = orderType switch
        {
            ElasticOrderType.DateAsc => sortDescriptor.Ascending(p => p.CreatedUtc),
            ElasticOrderType.DateDesc => sortDescriptor.Descending(p => p.CreatedUtc),
            ElasticOrderType.NameAsc => sortDescriptor.Ascending(p => p.FirstName).Ascending(p => p.LastName),
            ElasticOrderType.NameDesc => sortDescriptor.Descending(p => p.FirstName).Descending(p => p.LastName),
            ElasticOrderType.EmailAsc => sortDescriptor.Ascending(p => p.Email),
            ElasticOrderType.EmailDesc => sortDescriptor.Descending(p => p.Email),
            ElasticOrderType.EmailConfirmedAsc => sortDescriptor.Ascending(p => p.EmailConfirmed),
            ElasticOrderType.EmailConfirmedDesc => sortDescriptor.Descending(p => p.EmailConfirmed),
            ElasticOrderType.PhoneAsc => sortDescriptor.Ascending(p => p.Phone),
            ElasticOrderType.PhoneDesc => sortDescriptor.Descending(p => p.Phone),
            ElasticOrderType.PhoneConfirmedAsc => sortDescriptor.Ascending(p => p.PhoneNumberConfirmed),
            ElasticOrderType.PhoneConfirmedDesc => sortDescriptor.Descending(p => p.PhoneNumberConfirmed),
            _ => sortDescriptor.Descending(p => p.CreatedUtc)
        };

        return sortDescriptor;
    }
}