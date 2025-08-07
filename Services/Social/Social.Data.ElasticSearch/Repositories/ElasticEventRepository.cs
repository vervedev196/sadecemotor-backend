using System.Globalization;
using Microsoft.Extensions.Configuration;
using Nest;
using Social.Data.ElasticSearch.Abstractions;
using Social.Data.ElasticSearch.Constants;
using Social.Data.ElasticSearch.Entities;
using Social.Data.ElasticSearch.Enums;
using Social.Data.ElasticSearch.Interfaces;

namespace Social.Data.ElasticSearch.Repositories;

public class ElasticEventRepository(IConfiguration configuration) : ElasticGenericRepository<Event, Guid>(EntityConstants.Events, configuration), IElasticEventRepository
{
    private const string CreatedField = "created_at";
    private const string PostsField = "posts";
    private const string PostCreatedField = "posts.created_at";
    private const string StartDateField = "start_date";

    public async Task<ISearchResponse<Event>> Search(string keyword, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var response = await _elasticClient.SearchAsync<Event>(search => search
                .Index(_indexName)
                .From(pageIndex * pageSize)
                .Size(pageSize)
                .Source(filter => filter.Excludes(fields => fields.Field(p => p.EventPosts)))
                .Query(query => query
                    .MultiMatch(multiMatch => multiMatch
                        .Fields(fields => fields
                            .Field("name")
                            .Field("description")
                            .Field("location")
                        )
                        .Query(keyword)
                        .Type(TextQueryType.PhrasePrefix)
                    )
                )
            , cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<Event>> GetPopularEvents(EventSortType sortType, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var sort = sortType switch
        {
            EventSortType.Popular => new SortDescriptor<Event>().Descending(p => p.TotalAccounts),
            EventSortType.Recent => new SortDescriptor<Event>().Descending(p => p.CreatedAt),
            _ => new SortDescriptor<Event>().Descending(p => p.TotalAccounts)
        };
        
        var response = await _elasticClient.SearchAsync<Event>(search => search
            .Index(_indexName)
            .From(pageIndex * pageSize)
            .Size(pageSize)
            .Source(source => source.Excludes(fields => fields.Field(PostsField)))
            .Sort(_ => sort)
            .Query(query => query.MatchAll()), cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<Event>> GetEvents(EventFilterType filter, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture);
        var startDate = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day, 0, 0, 0, DateTimeKind.Utc).ToString("o", CultureInfo.InvariantCulture);
        var endDate = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day, 23, 59, 59, DateTimeKind.Utc).ToString("o", CultureInfo.InvariantCulture);
        QueryContainer[] filterQuery = filter switch
        {
            EventFilterType.Current => [new DateRangeQuery { Field = StartDateField, GreaterThanOrEqualTo = startDate, LessThanOrEqualTo = endDate }],
            EventFilterType.Past => [new DateRangeQuery { Field = StartDateField, LessThan = now }],
            EventFilterType.UpComing => [new DateRangeQuery { Field = StartDateField, GreaterThan = now }],
            _ => []
        };
        QueryContainer query = new BoolQuery
        {
            Should =
            [
                new MatchAllQuery(),
                new BoolQuery
                {
                    Should =
                    [
                        new NestedQuery
                        {
                            Path = PostsField,
                            Query = new MatchAllQuery(),
                            InnerHits = new InnerHits
                            {
                                Size = 2,
                                Sort =
                                [
                                    new FieldSort
                                    {
                                        Field = PostCreatedField,
                                        Order = SortOrder.Descending
                                    }
                                ]
                            }
                        }
                    ]
                }
            ],
            Filter = filterQuery
        };
        var response = await _elasticClient.SearchAsync<Event>(search => search
            .Index(_indexName)
            .From(pageIndex * pageSize)
            .Size(pageSize)
            .Source(source => source.Excludes(fields => fields.Field(PostsField)))
            .Sort(sort => sort.Ascending(StartDateField))
            .Query(_ => query), cancellationToken);
        return response;
    }
    
    public async Task<ISearchResponse<Event>> SearchEvents(EventFilterType filter, string? keyword, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture);
        var startDate = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day, 0, 0, 0, DateTimeKind.Utc).ToString("o", CultureInfo.InvariantCulture);
        var endDate = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day, 23, 59, 59, DateTimeKind.Utc).ToString("o", CultureInfo.InvariantCulture);
        QueryContainer[] filterQuery = filter switch
        {
            EventFilterType.Current => [new DateRangeQuery { Field = StartDateField, GreaterThanOrEqualTo = startDate, LessThanOrEqualTo = endDate }],
            EventFilterType.Past => [new DateRangeQuery { Field = StartDateField, LessThan = now }],
            EventFilterType.UpComing => [new DateRangeQuery { Field = StartDateField, GreaterThan = now }],
            _ => []
        };

        List<QueryContainer> must = [];
        List<QueryContainer> should = [];
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            must.Add(new MultiMatchQuery
            {
                Fields = new[] { "name", "description", "location" },
                Query = keyword,
                Type = TextQueryType.PhrasePrefix
            });
        }
        else
        {
            should.Add(new MatchAllQuery());
        }
        should.Add(new BoolQuery
        {
            Should =
            [
                new NestedQuery
                {
                    Path = PostsField,
                    Query = new MatchAllQuery(),
                    InnerHits = new InnerHits
                    {
                        Size = 2,
                        Sort =
                        [
                            new FieldSort
                            {
                                Field = PostCreatedField,
                                Order = SortOrder.Descending
                            }
                        ]
                    }
                }
            ]
        });
        QueryContainer query = new BoolQuery
        {
            Must = must,
            Should = should,
            Filter = filterQuery
        };
        var response = await _elasticClient.SearchAsync<Event>(search => search
            .Index(_indexName)
            .From(pageIndex * pageSize)
            .Size(pageSize)
            .Source(source => source.Excludes(fields => fields.Field(PostsField)))
            .Sort(sort => sort.Ascending(StartDateField))
            .Query(_ => query)
            , cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<Event>> GetMyEvents(Guid accountId, EventFilterType filter, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture);
        var startDate = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day, 0, 0, 0, DateTimeKind.Utc).ToString("o", CultureInfo.InvariantCulture);
        var endDate = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day, 23, 59, 59, DateTimeKind.Utc).ToString("o", CultureInfo.InvariantCulture);
        QueryContainer[] filterQuery = filter switch
        {
            EventFilterType.Current => [new DateRangeQuery { Field = StartDateField, GreaterThanOrEqualTo = startDate, LessThanOrEqualTo = endDate }],
            EventFilterType.Past => [new DateRangeQuery { Field = StartDateField, LessThan = now }],
            EventFilterType.UpComing => [new DateRangeQuery { Field = StartDateField, GreaterThan = now }],
            _ => []
        };
        QueryContainer query = new BoolQuery
        {
            Must =
            [
                new NestedQuery
                {
                    Path = "accounts",
                    Query = new TermQuery
                    {
                        Field = "accounts.account_id",
                        Value = accountId.ToString()
                    }
                }
            ],
            Should =
            [
                new MatchAllQuery(),
                new BoolQuery
                {
                    Should =
                    [
                        new NestedQuery
                        {
                            Path = PostsField,
                            Query = new MatchAllQuery(),
                            InnerHits = new InnerHits
                            {
                                Size = 2,
                                Sort =
                                [
                                    new FieldSort
                                    {
                                        Field = PostCreatedField,
                                        Order = SortOrder.Descending
                                    }
                                ]
                            }
                        }
                    ]
                }
            ],
            Filter = filterQuery
        };
        var response = await _elasticClient.SearchAsync<Event>(search => search
            .Index(_indexName)
            .From(pageIndex * pageSize)
            .Size(pageSize)
            .Source(source => source.Excludes(fields => fields.Field(PostsField)))
            .Sort(sort => sort.Ascending(StartDateField))
            .Query(_ => query), cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<Event>> GetEventPosts(Guid eventId, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var aggregation = new NestedAggregation("posts")
        {
            Path = "posts"
        };
        var query = new BoolQuery
        {
            Must =
            [
                new TermQuery
                {
                    Field = "id",
                    Value = eventId.ToString()
                },
                new NestedQuery
                {
                    Path = "posts",
                    Query = new MatchAllQuery(),
                    InnerHits = new InnerHits
                    {
                        From = pageIndex * pageSize,
                        Size = pageSize,
                        Sort =
                        [
                            new FieldSort
                            {
                                Field = PostCreatedField,
                                Order = SortOrder.Descending
                            }
                        ]
                    }
                }
            ]
        };
        var response = await _elasticClient.SearchAsync<Event>(search => search
            .Index(_indexName)
            .Source(false)
            .Aggregations(aggregation)
            .Query(_ => query), cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<Event>> GetEventPostById(Guid eventId, Guid postId, CancellationToken cancellationToken = default)
    {
        var query = new BoolQuery
        {
            Must =
            [
                new TermQuery
                {
                    Field = "id",
                    Value = eventId.ToString()
                },
                new NestedQuery
                {
                    Path = "posts",
                    Query = new TermQuery{ Field = "posts.id", Value = postId.ToString() }
                }
            ]
        };
        var response = await _elasticClient.SearchAsync<Event>(search => search
            .Index(_indexName)
            .Query(_ => query), cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<Event>> GetEventByDate(DateTime date, CancellationToken cancellationToken = default)
    {
        var startDate = new DateTime(date.Year, date.Month, date.Day, 0, 0, 0, DateTimeKind.Utc).ToString("o", CultureInfo.InvariantCulture);
        var endDate = new DateTime(date.Year, date.Month, date.Day, 23, 59, 59, DateTimeKind.Utc).ToString("o", CultureInfo.InvariantCulture);

        var response = await _elasticClient.SearchAsync<Event>(search => search
                .Index(_indexName)
                .Source(source => source.Excludes(fields => fields.Field(PostsField)))
                .Sort(sort => sort.Ascending(StartDateField))
                .Query(query => query.Bool(boolDescriptor => boolDescriptor
                        .Filter(filter => filter.DateRange(descriptor => descriptor
                            .Field(StartDateField)
                            .GreaterThan(startDate)
                            .LessThan(endDate))
                        )
                        .Should(
                            should => should.MatchAll(),
                            should => should.Bool(b =>
                                b.Should(s => s.Nested(nested => nested
                                        .Path(PostsField)
                                        .Query(nestedQuery => nestedQuery.MatchAll())
                                        .InnerHits(descriptor => descriptor
                                            .Size(2)
                                            .Sort(sort => sort.Descending(PostCreatedField))
                                        )
                                    )
                                )
                            )
                        )
                    )
                )
            , cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<Event>> GetEventById(Guid eventId, CancellationToken cancellationToken = default)
    {
        var response = await _elasticClient.SearchAsync<Event>(search => search
            .Index(_indexName)
            .Source(source => source.Excludes(fields => fields.Field(PostsField)))
            .Query(query => query.Bool(boolDescriptor => boolDescriptor
                .Filter(filter => filter.Term(term => term.Field("id").Value(eventId.ToString()))))
            ), cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<Event>> GetJoinedEvents(Guid accountId, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var response = await _elasticClient.SearchAsync<Event>(search => search
                .Index(_indexName)
                .From(pageIndex * pageSize)
                .Size(pageSize)
                .Source(descriptor => descriptor.Excludes(field => field.Field(PostsField)))
                .Sort(sort => sort.Descending(CreatedField))
                .Query(query => query
                    .Nested(descriptor => descriptor
                        .Path("accounts")
                        .Query(nestedQuery =>
                            nestedQuery.Term(term => term.Field("accounts.account_id").Value(accountId.ToString()))
                        )
                    )
                )
            , cancellationToken);
        return response;
    }
}