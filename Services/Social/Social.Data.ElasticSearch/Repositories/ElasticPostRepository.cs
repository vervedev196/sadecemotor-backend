using System.Globalization;
using Microsoft.Extensions.Configuration;
using Nest;
using Social.Data.ElasticSearch.Abstractions;
using Social.Data.ElasticSearch.Constants;
using Social.Data.ElasticSearch.Entities;
using Social.Data.ElasticSearch.Enums;
using Social.Data.ElasticSearch.Interfaces;

namespace Social.Data.ElasticSearch.Repositories;

public class ElasticPostRepository(IConfiguration configuration) : ElasticGenericRepository<Post, Guid>(EntityConstants.Post, configuration), IElasticPostRepository
{
    private const string PostTypeField = "post_type";
    private const string ShareTypeField = "share_type";

    public async Task<ISearchResponse<Post>> Search(string keyword, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var response = await _elasticClient.SearchAsync<Post>(search => search
                .Index(_indexName)
                .From(pageIndex * pageSize)
                .Size(pageSize)
                .Query(query => query.Bool(boolDescriptor => boolDescriptor
                        .Must(
                            must => must.MatchPhrasePrefix(prefix => prefix.Field("content").Query(keyword)),
                            must => must.Bool(descriptor => descriptor.MustNot(not => not
                                    .Term(term => term.Field(ShareTypeField).Value((int)ElasticPostShareType.PrivateCommunity))
                                )
                            )
                        )
                    )
                ),
            cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<Post>> Search(string keyword, ElasticPostFilterType postType, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        List<QueryContainer> must = [];
        if (postType != ElasticPostFilterType.All)
        {
            must.Add(new TermQuery { Field = PostTypeField, Value = (int)postType });
        }
        else
        {
            must.Add(new TermsQuery
            {
                Field = PostTypeField, Terms =
                [
                    (int)ElasticPostFilterType.Post,
                    (int)ElasticPostFilterType.Event,
                    (int)ElasticPostFilterType.Listing,
                    (int)ElasticPostFilterType.Route
                ]
            });
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            must.Add(new MatchPhrasePrefixQuery { Field = "content", Query = keyword });
        }

        QueryContainer? query = new BoolQuery
        {
            Must = must
        };
        
        var response = await _elasticClient.SearchAsync<Post>(search => search
            .Index(_indexName)
            .Source(source => source.Excludes(fields => fields.Fields("event.posts", "event.accounts")))
            .From(pageIndex * pageSize)
            .Size(pageSize)
            .Sort(descriptor => descriptor.Descending(post => post.CreatedAt))
            .Query(_ => query), cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<Post>> GetFeed(ElasticPostFilterType? postType, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        QueryContainer? term;
        if (postType != null && postType != ElasticPostFilterType.All)
        {
            term = new BoolQuery
            {
                Must =
                [
                    new TermQuery { Field = PostTypeField, Value = (int)postType },
                    new BoolQuery
                    {
                        Should =
                        [
                            new TermQuery { Field = ShareTypeField, Value = (int)ElasticPostShareType.Public },
                            new TermQuery { Field = ShareTypeField, Value = (int)ElasticPostShareType.PublicCommunity }
                        ]
                    }
                ]
            };
        }
        else
        {
            term = new BoolQuery
            {
                Should =
                [
                    new TermQuery { Field = ShareTypeField, Value = (int)ElasticPostShareType.Public },
                    new TermQuery { Field = ShareTypeField, Value = (int)ElasticPostShareType.PublicCommunity }
                ]
            };
        }

        var response = await _elasticClient.SearchAsync<Post>(search => search
            .Index(_indexName)
            .Source(source => source.Excludes(fields => fields.Fields("event.posts", "event.accounts")))
            .From(pageIndex * pageSize)
            .Size(pageSize)
            .Sort(descriptor => descriptor.Descending(post => post.CreatedAt))
            .Query(_ => term), cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<Post>> GetFeedByFilter(string? keyword, ElasticPostFilterType? postType, int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        List<QueryContainer> must = [];
        if (postType != null && postType != ElasticPostFilterType.All)
        {
            must.Add(new TermQuery { Field = PostTypeField, Value = (int)postType });
        }
        else
        {
            must.Add(new TermsQuery
            {
                Field = PostTypeField, Terms =
                [
                    (int)ElasticPostFilterType.Post,
                    (int)ElasticPostFilterType.Event,
                    (int)ElasticPostFilterType.Listing,
                    (int)ElasticPostFilterType.Route
                ]
            });
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            must.Add(new MatchPhrasePrefixQuery { Field = "content", Query = keyword });
        }

        QueryContainer? query = new BoolQuery
        {
            Must = must
        };
        
        var response = await _elasticClient.SearchAsync<Post>(search => search
            .Index(_indexName)
            .Source(source => source.Excludes(fields => fields.Fields("event.posts", "event.accounts")))
            .From(pageIndex * pageSize)
            .Size(pageSize)
            .Sort(descriptor => descriptor.Descending(post => post.CreatedAt))
            .Query(_ => query), cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<Post>> GetFeedByAccountId(Guid accountId, ElasticProfileFeedFilterType? filterType, int pageIndex = 0, int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        QueryContainer? query;
        var accountQuery = new TermQuery { Field = "account_id", Value = accountId.ToString() };
        var mustNotQuery = new QueryContainer[]
        {
            new TermQuery { Field = ShareTypeField, Value = (int)ElasticPostShareType.PrivateCommunity }
        };
        if (filterType == ElasticProfileFeedFilterType.All)
        {
            query = new BoolQuery
            {
                Should =
                [
                    accountQuery,
                    new NestedQuery
                    {
                        Path = "likes",
                        Query = new TermQuery
                        {
                            Field = "likes.account_id",
                            Value = accountId.ToString()
                        }
                    },
                    new NestedQuery
                    {
                        Path = "comments",
                        Query = new TermQuery
                        {
                            Field = "comments.account_id",
                            Value = accountId.ToString()
                        },
                        InnerHits = new InnerHits
                        {
                            Size = 2,
                            Sort =
                            [
                                new FieldSort
                                {
                                    Field = "comments.created_at",
                                    Order = SortOrder.Ascending
                                }
                            ]
                        }
                    }
                ],
                MustNot = mustNotQuery
            };
        }
        else if (filterType == ElasticProfileFeedFilterType.Post)
        {
            query = new BoolQuery
            {
                Must =
                [
                    accountQuery,
                    new TermQuery { Field = PostTypeField, Value = (int)ElasticPostFilterType.Post }
                ],
                MustNot = mustNotQuery
            };
        }
        else if (filterType == ElasticProfileFeedFilterType.Event)
        {
            query = new BoolQuery
            {
                Must =
                [
                    accountQuery,
                    new TermQuery { Field = PostTypeField, Value = (int)ElasticPostFilterType.Event }
                ],
                MustNot = mustNotQuery
            };
        }
        else if (filterType == ElasticProfileFeedFilterType.Listing)
        {
            query = new BoolQuery
            {
                Must =
                [
                    accountQuery,
                    new TermQuery { Field = PostTypeField, Value = (int)ElasticPostFilterType.Listing }
                ],
                MustNot = mustNotQuery
            };
        }
        else if (filterType == ElasticProfileFeedFilterType.Route)
        {
            query = new BoolQuery
            {
                Must =
                [
                    accountQuery,
                    new TermQuery { Field = PostTypeField, Value = (int)ElasticPostFilterType.Route }
                ],
                MustNot = mustNotQuery
            };
        }
        else if (filterType == ElasticProfileFeedFilterType.Comments)
        {
            query = new BoolQuery
            {
                Should =
                [
                    new NestedQuery
                    {
                        Path = "comments",
                        Query = new TermQuery
                        {
                            Field = "comments.account_id",
                            Value = accountId.ToString()
                        },
                        InnerHits = new InnerHits
                        {
                            Size = 2,
                            Sort =
                            [
                                new FieldSort
                                {
                                    Field = "comments.created_at",
                                    Order = SortOrder.Ascending
                                }
                            ]
                        }
                    }
                ],
                MustNot = mustNotQuery
            };
        }
        else if (filterType == ElasticProfileFeedFilterType.Likes)
        {
            query = new BoolQuery
            {
                Should =
                [
                    new NestedQuery
                    {
                        Path = "likes",
                        Query = new TermQuery
                        {
                            Field = "likes.account_id",
                            Value = accountId.ToString()
                        }
                    }
                ],
                MustNot = mustNotQuery
            };
        }
        else
        {
            query = new BoolQuery
            {
                Should =
                [
                    accountQuery,
                    new NestedQuery
                    {
                        Path = "likes",
                        Query = new TermQuery
                        {
                            Field = "likes.account_id",
                            Value = accountId.ToString()
                        }
                    },
                    new NestedQuery
                    {
                        Path = "comments",
                        Query = new TermQuery
                        {
                            Field = "comments.account_id",
                            Value = accountId.ToString()
                        },
                        InnerHits = new InnerHits
                        {
                            Size = 2,
                            Sort =
                            [
                                new FieldSort
                                {
                                    Field = "comments.created_at",
                                    Order = SortOrder.Ascending
                                }
                            ]
                        }
                    }
                ],
                MustNot = mustNotQuery
            };
        }

        var response = await _elasticClient.SearchAsync<Post>(search => search
            .Index(_indexName)
            .From(pageIndex * pageSize)
            .Size(pageSize)
            .Sort(descriptor => descriptor.Descending(post => post.CreatedAt))
            .Query(_ => query), cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<Post>> GetPostsByCommunityId(Guid communityId, ElasticPostFilterType postType, ElasticCommunityFeedSortType sortType, int pageIndex = 0, int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var sortQuery = new SortDescriptor<Post>();
        if (sortType == ElasticCommunityFeedSortType.Newest)
        {
            sortQuery.Descending(post => post.CreatedAt);
        }
        else
        {
            sortQuery.Ascending(post => post.CreatedAt);
        }

        QueryContainer? term = null;
        term &= new NestedQuery
        {
            Path = "communities",
            Query = new TermQuery
            {
                Field = "communities.id",
                Value = communityId.ToString()
            }
        };

        if (postType != ElasticPostFilterType.All)
        {
            term &= new TermQuery { Field = PostTypeField, Value = (int)postType };
        }

        var response = await _elasticClient.SearchAsync<Post>(search => search
            .Index(_indexName)
            .From(pageIndex * pageSize)
            .Size(pageSize)
            .Sort(_ => sortQuery)
            .Query(query => query.Bool(boolDescriptor => boolDescriptor.Must(term))), cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<Post>> GetPostById(Guid postId, CancellationToken cancellationToken = default)
    {
        var response = await _elasticClient.SearchAsync<Post>(search => search
                .Index(_indexName)
                .Query(query => query.Term(term => term.Field("id").Value(postId.ToString()))),
            cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<Post>> GetFeedByDate(DateTime dateTime, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var startDate = dateTime.ToString("o", CultureInfo.InvariantCulture);
        var query = new BoolQuery
        {
            Must =
            [
                new DateRangeQuery { Field = "created_at", LessThanOrEqualTo = startDate, Format = "strict_date_optional_time_nanos" },
                new TermQuery { Field = "discoverable", Value = true }
            ]
        };

        var response = await _elasticClient.SearchAsync<Post>(search => search
            .Index(_indexName)
            .Size(pageSize).RequestConfiguration(r => r.DisableDirectStreaming())
            .Sort(sort => sort.Descending(p => p.CreatedAt))
            .Query(_ => query), cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<Post>> GetLikedPostsByDate(Guid accountId, DateTime dateTime, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var startDate = dateTime.ToString("o", CultureInfo.InvariantCulture);
        var query = new BoolQuery
        {
            Must =
            [
                new DateRangeQuery { Field = "created_at", LessThanOrEqualTo = startDate, Format = "strict_date_optional_time_nanos" },
                new TermQuery { Field = "discoverable", Value = true },
                new NestedQuery
                {
                    Path = "likes",
                    Query = new TermQuery
                    {
                        Field = "likes.account_id",
                        Value = accountId.ToString()
                    }
                }
            ]
        };

        var response = await _elasticClient.SearchAsync<Post>(search => search
            .Index(_indexName)
            .Size(pageSize)
            .Sort(sort => sort.Ascending(p => p.CreatedAt))
            .Query(_ => query), cancellationToken);
        return response;
    }
}