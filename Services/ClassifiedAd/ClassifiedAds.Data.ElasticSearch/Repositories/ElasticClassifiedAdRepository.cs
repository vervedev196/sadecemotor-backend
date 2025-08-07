using ClassifiedAds.Data.ElasticSearch.Abstractions;
using ClassifiedAds.Data.ElasticSearch.Constants;
using ClassifiedAds.Data.ElasticSearch.Entities;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.FeatureManagement;
using Nest;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Services.Insider.Models;

namespace ClassifiedAds.Data.ElasticSearch.Repositories;

public class ElasticClassifiedAdRepository(IConfiguration configuration, IFeatureManager featureManager)
    : ElasticGenericRepository<ClassifiedAd, Guid>(EntityConstants.ClassifiedAd, configuration),
        IElasticClassifiedAdRepository
{
    public async Task<ISearchResponse<ClassifiedAd>> SearchBasic(string keyword,
        CancellationToken cancellationToken = default)
    {
        int.TryParse(keyword, out var number);

        var response = await _elasticClient.SearchAsync<ClassifiedAd>(search => search
                .Index(_indexName)
                .Size(0)
                .RequestConfiguration(r => r.DisableDirectStreaming())
                .Query(query => query
                    .Bool(b => b
                        .Must(m => m.Term(t => t.Field("status").Value((int)ElasticClassifiedAdStatusType.Active)),
                            m => m.Bool(mb => mb.Should(
                                s => s.MultiMatch(multiMatch => multiMatch
                                    .Fields(fields => fields
                                        .Field("title")
                                        .Field("description")
                                        .Field("brand.name")
                                        .Field("commercial_title")
                                    )
                                    .Query(keyword)
                                    .Type(TextQueryType.PhrasePrefix)),
                                s => s.Term(m => m.Field("classified_ad_number").Value(number))
                            ))
                        )
                    )
                )
                .Aggregations(aa => aa
                    .Terms("category", st => st
                        .Field("category.category_type")
                        .Aggregations(ba => ba
                            .TopHits("top_hits", th => th
                                .Size(5)
                            )
                        )
                    )
                )
            , cancellationToken);


        return response;
    }

    public async Task<ISearchResponse<ClassifiedAd>> Search(string keyword,
        CancellationToken cancellationToken = default)
    {
        int.TryParse(keyword, out var number);

        var response = await _elasticClient.SearchAsync<ClassifiedAd>(search => search
                .Index(_indexName)
                .Size(0)
                .Query(query => query
                    .Bool(b => b
                        .Should(s => s.MultiMatch(multiMatch => multiMatch
                                .Fields(fields => fields
                                    .Field("title")
                                    .Field("description")
                                )
                                .Query(keyword)
                                .Type(TextQueryType.PhrasePrefix)),
                            s => s.Term(m => m.Field("classified_ad_number").Value(number))
                        )
                    )
                )
                .Aggregations(a => a
                    .Filter("motorcycle", f => f
                        .Filter(ff => ff
                            .Term(t => t.Field("category.category_type").Value(0))
                        )
                        .Aggregations(aa => aa
                            .Terms("brand", st => st
                                .Field("brand_id")
                                .Aggregations(ba => ba
                                    .TopHits("brand_top_hits", th => th
                                        .Size(1)
                                    )
                                )
                            )
                        )
                    )
                    .Filter("other", f => f
                        .Filter(ff => ff
                            .Bool(bb => bb
                                .MustNot(mn => mn
                                    .Term(t => t.Field("category.category_type").Value(0))
                                )
                            )
                        )
                        .Aggregations(aa => aa
                            .Terms("category", st => st
                                .Field("category.id")
                                .Aggregations(ba => ba
                                    .TopHits("top_hits", th => th
                                        .Size(1)
                                    )
                                )
                            )
                        )
                    )
                )
            , cancellationToken);


        return response;
    }

    public async Task<ISearchResponse<ClassifiedAd>> GetByStatus(ElasticClassifiedAdStatusType status,
        int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var response = await _elasticClient.SearchAsync<ClassifiedAd>(search => search
            .Index(_indexName)
            .From(pageIndex * pageSize)
            .Size(pageSize)
            .Source(s => s.Includes(i =>
                i.Field("id").Field("status").Field("media").Field("title").Field("created_utc")
                    .Field("classified_ad_number")))
            .Sort(s => s.Descending(d => d.CreatedUtc))
            .Query(query => query.Term(t =>
                t.Field("status")
                    .Value((int)status))
            ), cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<ClassifiedAd>> Search(string keyword, int pageIndex = 0, int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var response = await _elasticClient.SearchAsync<ClassifiedAd>(search => search
                .Index(_indexName)
                .From(pageIndex)
                .Size(pageSize)
                .Query(query => query
                    .MultiMatch(multiMatch => multiMatch
                        .Fields(fields => fields
                            .Field("title")
                            .Field("description")
                            .Field("classified_ad_number")
                        )
                        .Query(keyword)
                        .Type(TextQueryType.PhrasePrefix)
                    )
                )
            , cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<ClassifiedAd>> Filter(string keyword, int pageIndex = 0, int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var response = await _elasticClient.SearchAsync<ClassifiedAd>(search => search
                .Index(_indexName)
                .From(pageIndex)
                .Size(pageSize)
                .Query(query => query.MatchPhrasePrefix(match => match
                    .Field("title")
                    .Query(keyword))),
            cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<ClassifiedAd>> Search(string? keyword, Guid? categoryId,
        ElasticCategoryType? categoryType, Guid? brandId,
        Guid? modelId, Guid? cityId, Guid? townId, ElasticClassifiedAdStatusType? classifiedAdStatus,
        DateTime? startDate, DateTime? endDate, List<ElasticAcceleratePlace>? acceleratePlaces, List<Guid>? customerId,
        int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var mustQuery = new List<QueryContainer>();
        var mustNotQuery = new List<QueryContainer>();
        var descriptor = new QueryContainerDescriptor<ClassifiedAd>();

        if (!string.IsNullOrEmpty(keyword))
        {
            int.TryParse(keyword, out var number);
            mustQuery.Add(new QueryContainerDescriptor<ClassifiedAd>().Bool(b => b
                .Should(s =>
                        s.MultiMatch(multiMatch => multiMatch
                            .Fields(fields => fields
                                .Field("title")
                            )
                            .Query(keyword)
                            .Type(TextQueryType.PhrasePrefix)),
                    s => s.Term(m => m.Field("classified_ad_number").Value(number)
                    )
                )
            ));
        }

        if (categoryType.HasValue)
        {
            mustQuery.Add(descriptor.Term(term =>
                term.Field("category.category_type").Value(categoryType.Value))
            );
        }

        if (categoryId.HasValue)
        {
            mustQuery.Add(descriptor.Bool(b => b.Should(
                    s => s.Term(term => term.Field("category_id").Value(categoryId.Value.ToString())))
                )
            );
        }

        if (brandId.HasValue)
        {
            mustQuery.Add(descriptor.Term(term => term.Field("brand_id").Value(brandId.Value.ToString())));
        }

        if (modelId.HasValue)
        {
            mustQuery.Add(descriptor.Term(term =>
                term.Field("brand_model_id").Value(modelId.Value.ToString())));
        }

        if (cityId.HasValue)
        {
            mustQuery.Add(descriptor.Term(term => term.Field("city_id").Value(cityId.Value.ToString())));
        }

        if (townId.HasValue)
        {
            mustQuery.Add(descriptor.Term(term => term.Field("town_id").Value(townId.Value.ToString())));
        }

        if (classifiedAdStatus.HasValue)
        {
            mustQuery.Add(descriptor.Term(term => term.Field("status").Value(classifiedAdStatus.Value)));
        }

        if (startDate.HasValue)
        {
            startDate = startDate.Value.Date;
            mustQuery.Add(descriptor.DateRange(range => range.Field("approved_at").GreaterThan(startDate)));
        }

        if (endDate.HasValue)
        {
            endDate = endDate.Value.Date.AddDays(1).AddSeconds(-1);
            mustQuery.Add(descriptor.DateRange(range => range.Field("approved_at").LessThan(endDate)));
        }

        if (customerId is { Count: > 0 })
        {
            mustQuery.Add(new QueryContainerDescriptor<ClassifiedAd>()
            .Terms(terms => terms.Field("customer_id").Terms(customerId.Select(x => x.ToString()))));
        }

        if (acceleratePlaces is { Count: > 0 })
        {
            mustQuery.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Nested(n => n
                    .Path("accelerate_packages")
                    .Query(q =>
                        q.Bool(b => b
                            .Must(m => 
                                m.Terms(t => t.Field("accelerate_packages.accelerate_place").Terms(acceleratePlaces)) &&
                                m.Term(t => t.Field("accelerate_packages.status").Value((int)ElasticAcceleratePackageStatus.Active))
                            )
                        )
                    )
                ));
        }

        var from = pageIndex * pageSize;

        var response = await _elasticClient.SearchAsync<ClassifiedAd>(search => search
                .Index(_indexName)
                .From(from)
                .Size(pageSize)
                .Sort(sort => sort.Descending("approved_at"))
                .Query(q => q.Bool(b => b.Must(mustQuery.ToArray()).MustNot(mustNotQuery.ToArray())))
            , cancellationToken);

        return response;
    }

    public async Task<ISearchResponse<ClassifiedAd>> Filter(GetClassifiedAdsFilterModel filter, int from,
        int size, ElasticAcceleratePlace? acceleratePlace, List<Guid> excludeIds = null)
    {
        var mustContainers = new List<QueryContainer>();

        mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>().Term(term =>
            term.Field(f => f.Status).Value((int)ElasticClassifiedAdStatusType.Active)));

        if (filter is { SearchTerm: not null })
        {
            int.TryParse(filter.SearchTerm, out var number);

            var shouldQueries = new List<Func<QueryContainerDescriptor<ClassifiedAd>, QueryContainer>>
            {
                s => s.MultiMatch(m => m
                    .Fields(f => f
                        .Field("title")
                        .Field("description")
                        .Field("brand.name"))
                    .Query(filter.SearchTerm))
            };

            if (number > 0)
            {
                shouldQueries.Add(s => s.Term(m => m
                    .Field("classified_ad_number")
                    .Value(number)));
            }

            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Bool(b => b.Should(shouldQueries.ToArray())));
        }

        /*
        if (filter is { AcceleratePlace: not null })
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Bool(b =>
                    b.Should(s => s.Bool(b => b
                            .Must(m => m.Term(t => t.Field("accelerate_packages.accelerate_place")
                                    .Value(filter.AcceleratePlace.ToString())),
                                m => m.DateRange(r => r.Field("accelerate_packages.end_date")
                                    .GreaterThan(DateTime.UtcNow)
                                    .Relation(RangeRelation.Within))
                            )
                        )
                    ))
            );
        }
        */

        if (filter is { CategoryId: not null })
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Term(term => term.Field("category_id").Value(filter.CategoryId.ToString()))
            );
        }

        if (filter is { CategoryType: not null })
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Term(term => term.Field("category.category_type").Value((int)filter.CategoryType))
            );
        }

        if (filter is { BrandIds.Count: > 0 })
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Terms(terms => terms.Field("brand_id").Terms(filter.BrandIds.Select(x => x.ToString())))
            );
        }

        if (filter is { BrandModelIds.Count: > 0 })
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Terms(terms => terms.Field("brand_model_id").Terms(filter.BrandModelIds.Select(x => x.ToString())))
            );
        }

        if (filter is { VehicleTypeIds.Count: > 0 })
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Terms(terms =>
                    terms.Field("brand_model.vehicle_type.id").Terms(filter.VehicleTypeIds.Select(x => x.ToString())))
            );
        }

        if (filter is { CityIds.Count: > 0 })
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Terms(terms => terms.Field("city_id").Terms(filter.CityIds.Select(x => x.ToString())))
            );
        }

        if (excludeIds.Count > 0)
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Bool(b => b
                    .MustNot(m => m.Terms(t => t.Field("id").Terms(excludeIds.Select(x => x.ToString())))
                    )
                )
            );
        }

        if (filter is { TownIds.Count: > 0 })
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Terms(terms => terms.Field("town_id").Terms(filter.TownIds.Select(x => x.ToString())))
            );
        }

        if (filter is { MinPrice: not null })
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Range(range => range.Field("price").GreaterThanOrEquals((double)filter.MinPrice.Value))
            );
        }

        if (filter is { MaxPrice: not null })
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Range(range => range.Field("price").LessThanOrEquals((double)filter.MaxPrice.Value))
            );
        }

        if (filter is { HasImage: true })
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Bool(b => b
                    .Must(m =>
                        m.Nested(mn => mn
                            .Path("media")
                            .Query(q => q.Term(t => t.Field("media.type").Value(0)))
                        )
                    )
                )
            );
        }

        if (filter is { HasVideo: true })
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Bool(b => b
                    .Must(m =>
                        m.Nested(mn => mn
                            .Path("media")
                            .Query(q => q.Term(t => t.Field("media.type").Value(1)))
                        )
                    )
                )
            );
        }

        if (filter is { HasEngineVideo: true })
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Bool(b => b
                    .Must(m =>
                        m.Nested(mn => mn
                            .Path("media")
                            .Query(q => q.Term(t => t.Field("media.type").Value(2)))
                        )
                    )
                )
            );
        }

        if (filter.MetadataFilters is { Count: > 0 })
        {
            foreach (var f in filter.MetadataFilters)
            {
                if (f is { TypeSlug: not null })
                {
                    ConditionForMetadataSlugs(f, mustContainers);
                }
                else
                {
                    ConditionForMetadataIds(f, mustContainers);
                }
            }
        }

        //generate order by for ClassifiedAdFilterOrder enum
        Func<SortDescriptor<ClassifiedAd>, IPromise<IList<ISort>>> sort = s => filter.OrderBy switch
        {
            ClassifiedAdFilterOrder.DateAsc => s.Ascending("approved_at"),
            ClassifiedAdFilterOrder.DateDesc => s.Descending("approved_at"),
            ClassifiedAdFilterOrder.PriceAsc => s.Ascending("price"),
            ClassifiedAdFilterOrder.PriceDesc => s.Descending("price"),
            ClassifiedAdFilterOrder.KilometerAsc => s.Ascending("extra_fields.kilometer"),
            ClassifiedAdFilterOrder.KilometerDesc => s.Descending("extra_fields.kilometer"),
            ClassifiedAdFilterOrder.YearAsc => s.Ascending("extra_fields.year"),
            ClassifiedAdFilterOrder.YearDesc => s.Descending("extra_fields.year"),
            _ => s.Descending("approved_at"),
        };

        var mustNotContainers = new List<QueryContainer>();
        if (acceleratePlace.HasValue)
        {
            var nested = new NestedQuery
            {
                Path = "accelerate_packages",
                Query = new BoolQuery
                {
                    Must = new List<QueryContainer>
                    {
                        new TermQuery
                        {
                            Field = "accelerate_packages.accelerate_place",
                            Value = (int)acceleratePlace
                        },
                        new TermQuery
                        {
                            Field = "accelerate_packages.status",
                            Value = (int)ElasticAcceleratePackageStatus.Active
                        },
                        new DateRangeQuery
                        {
                            Field = "accelerate_packages.end_date",
                            GreaterThanOrEqualTo = DateTime.UtcNow.ToString("o"),
                            Format = "strict_date_optional_time_nanos"
                        }
                    }
                }
            };

            mustNotContainers.Add(nested);
        }

        var response = await _elasticClient.SearchAsync<ClassifiedAd>(search => search
            .Index(_indexName)
            .Source(options => options.Excludes(field => field.Fields(
                "metadata",
                "description",
                "brand",
                "brand_model",
                "view_counts",
                "category",
                "town",
                "price_history",
                "publication_end_date",
                "approved_at"
            )))
            .Sort(sort)
            .From(from)
            .Size(size).RequestConfiguration(r => r.DisableDirectStreaming())
            .Query(q => q.Bool(b => b.Must(mustContainers.ToArray()).MustNot(mustNotContainers.ToArray())))
            .Aggregations(a => a
                .Terms("brand", t => t.Field("brand_id").Size(500))
                .Terms("model", t => t.Field("brand_model_id").Size(5000))
                .Terms("city", t => t.Field("city_id").Size(100))
                .Terms("town", t => t.Field("town_id").Size(1000))
                .Terms("vehicleType", t => t.Field("brand_model.vehicle_type.id").Size(200))
                .Terms("category", t => t.Field("category_id").Size(200))
                .Nested("metadata", t => t.Path("metadata").Aggregations(aa => aa
                    .Terms("metadataType", tt => tt.Field("metadata.metadata_value_id").Size(10_000))
                ))
            )
        );
        return response;
    }

    public async Task<ISearchResponse<ClassifiedAd>> GetShowcase(bool isShowcaseEnabled, Guid? vehicleTYpeId, int size, List<Guid>? excludeIds)
    {
        var mustContainers = new List<QueryContainer>();

        mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
            .Term(term => term.Field("status").Value((int)ElasticClassifiedAdStatusType.Active))
        );

        if (isShowcaseEnabled)
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Nested(n => n
                    .Path("accelerate_packages")
                    .Query(q =>
                        q.Bool(b =>
                            b.Should(s => s.Bool(bx => bx
                                    .Must(m => m.Term(t => t.Field("accelerate_packages.accelerate_place")
                                            .Value((int)AcceleratePlace.Showcase)),
                                        m => m.DateRange(r => r.Field("accelerate_packages.end_date")
                                            .GreaterThan(DateTime.UtcNow)
                                            .Relation(RangeRelation.Within))
                                    )
                                )
                            )
                        )
                    )
                )
            );
        }

        if (vehicleTYpeId.HasValue)
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>().Term(terms =>
                terms.Field("brand_model.vehicle_type.id").Value(vehicleTYpeId.Value.ToString())));
        }

        if (excludeIds is { Count: > 0 })
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Bool(b => b
                    .MustNot(m => m.Terms(t => t.Field("id").Terms(excludeIds.Select(x => x.ToString())))
                    )
                )
            );
        }

        QueryContainerDescriptor<ClassifiedAd> query = new QueryContainerDescriptor<ClassifiedAd>();
        if (isShowcaseEnabled)
        {
            query.Bool(b => b.Must(mustContainers.ToArray()));
        }
        else
        {
            query.FunctionScore(f =>
                f.Functions(fx =>
                        fx.RandomScore(r => r.Seed(DateTime.Now.Millisecond)))
                    .Query(qx => qx.Bool(b => b.Must(mustContainers.ToArray()))));
        }

        var response = await _elasticClient.SearchAsync<ClassifiedAd>(search => search
            .Index(_indexName)
            .Source(options => options.Excludes(field => field.Fields(
                "metadata",
                "description",
                "brand",
                "brand_model",
                "view_counts",
                "category",
                "town",
                "price_history",
                "publication_end_date",
                "approved_at"
            )))
            .Size(16).RequestConfiguration(r => r.DisableDirectStreaming())
            .Sort(s => s.Ascending("view_counts.showcase_view_count"))
            .Query(q => query));


        return response;
    }

    public async Task<ISearchResponse<ClassifiedAd>> GetShowcaseList(CategoryType? categoryType, Guid? cityId,
        Guid? townId, int? dateRangeByDay, bool? onlyNewListings, Guid? individualSellerTypeId, Guid? individualSellerValueId,
        ClassifiedAdFilterOrder? orderBy, int pageIndex, int pageSize)
    {
        var mustContainers = new List<QueryContainer>();

        mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
            .Bool(b =>
                b.Must(
                    m => m.Term(term => term.Field("status").Value((int)ElasticClassifiedAdStatusType.Active))
                )
            )
        );

        if (categoryType.HasValue)
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Bool(b =>
                    b.Must(
                        m => m.Term(term => term.Field("category.category_type").Value((int)categoryType))
                    )
                )
            );
        }

        var isShowcaseEnabled = await featureManager.IsEnabledAsync(FeatureConstants.EnableShowcase);

        if (isShowcaseEnabled)
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Nested(n => n
                    .Path("accelerate_packages")
                    .Query(q =>
                        q.Bool(b =>
                            b.Should(s => s.Bool(bx => bx
                                    .Must(m => m.Term(t => t.Field("accelerate_packages.accelerate_place")
                                            .Value((int)AcceleratePlace.Showcase)),
                                        m => m.DateRange(r => r.Field("accelerate_packages.end_date")
                                            .GreaterThan(DateTime.UtcNow)
                                            .Relation(RangeRelation.Within))
                                    )
                                )
                            )
                        )
                    )
                )
            );
        }

        if (cityId.HasValue)
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>().Term(terms =>
                terms.Field(f => f.CityId).Value(cityId)));
        }

        if (townId.HasValue)
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>().Term(terms =>
                terms.Field(f => f.TownId).Value(townId)));
        }

        if (dateRangeByDay.HasValue)
        {
            var date = DateTime.UtcNow.AddDays(dateRangeByDay.Value * -1);
            mustContainers.Add(
                new QueryContainerDescriptor<ClassifiedAd>().DateRange(d => d.Field(f => f.ApprovedAt).GreaterThanOrEquals(date)));
        }

        if (onlyNewListings == true)
        {
            mustContainers.Add(
                new QueryContainerDescriptor<ClassifiedAd>().Term(t => t.Field(f => f.ExtraFields.Kilometer).Value(0)));
        }

        if (individualSellerTypeId is not null)
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Nested(n => n
                    .Path("metadata")
                    .Query(q =>
                        q.Bool(b => b
                            .Must(
                                m => m.Term(t => t.Field("metadata.metadata_type_id").Value(individualSellerTypeId.ToString())),
                                m => m.Terms(t =>
                                    t.Field("metadata.metadata_value_id")
                                        .Terms(individualSellerValueId.ToString())))
                        )
                    )
                )
            );
        }

        Func<SortDescriptor<ClassifiedAd>, IPromise<IList<ISort>>> sort = s => orderBy switch
        {
            ClassifiedAdFilterOrder.DateAsc => s.Ascending("approved_at"),
            ClassifiedAdFilterOrder.DateDesc => s.Descending("approved_at"),
            ClassifiedAdFilterOrder.PriceAsc => s.Ascending("price"),
            ClassifiedAdFilterOrder.PriceDesc => s.Descending("price"),
            ClassifiedAdFilterOrder.KilometerAsc => s.Ascending("extra_fields.kilometer"),
            ClassifiedAdFilterOrder.KilometerDesc => s.Descending("extra_fields.kilometer"),
            ClassifiedAdFilterOrder.YearAsc => s.Ascending("extra_fields.year"),
            ClassifiedAdFilterOrder.YearDesc => s.Descending("extra_fields.year"),
            _ => s.Descending("approved_at"),
        };

        var response = await _elasticClient.SearchAsync<ClassifiedAd>(search => search
            .Index(_indexName)
            .Source(options => options.Excludes(field => field.Fields(
                "metadata",
                "description",
                "brand",
                "brand_model",
                "view_counts",
                "category",
                "town",
                "price_history",
                "publication_end_date",
                "approved_at"
            )))
            .Sort(sort)
            .From(pageIndex * pageSize)
            .Size(pageSize).RequestConfiguration(r => r.DisableDirectStreaming())
            .Query(q => q.Bool(b => b.Must(mustContainers.ToArray())))
        );

        return response;
    }

    public async Task<ISearchResponse<ClassifiedAd>> GetByDate(DateTime dateTime, int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var query = new BoolQuery
        {
            Must = new QueryContainer[]
            {
                new DateRangeQuery
                {
                    Field = "approved_at", LessThan = dateTime.ToString("o"),
                    Format = "strict_date_optional_time_nanos"
                },
                new TermQuery { Field = "status", Value = 2 }
            }
        };

        var response = await _elasticClient.SearchAsync<ClassifiedAd>(search => search
            .Index(_indexName)
            .Size(pageSize).RequestConfiguration(r => r.DisableDirectStreaming())
            .Sort(sort => sort.Descending(p => p.ApprovedAt))
            .Query(_ => query), cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<ClassifiedAd>> GetActiveBrands(Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        var response = await _elasticClient.SearchAsync<ClassifiedAd>(search => search
            .Index(_indexName)
            .From(0)
            .Size(0)
            .Query(query => query.Bool(b => b.Must(m => m.Term(t => t.Field("status").Value((int)ElasticClassifiedAdStatusType.Active)),
                m => m.Term(term => term.Field("category_id").Value(categoryId)))))
            .Aggregations(a => a
                .Terms("brand_ids", t => t.Field("brand_id").Size(500))), cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<ClassifiedAd>> GetActiveBrandModels(Guid brandId,
        CancellationToken cancellationToken = default)
    {
        var response = await _elasticClient.SearchAsync<ClassifiedAd>(search => search
            .Index(_indexName)
            .From(0)
            .Size(0)
            .Query(query => query.Bool(b => b
                .Must(
                    m => m.Term(t => t.Field("status").Value((int)ElasticClassifiedAdStatusType.Active)),
                    m => m.Term(t => t.Field("brand_id").Value(brandId))))
            )
            .Aggregations(a => a
                .Terms("brand_model_ids", t => t.Field("brand_model_id").Size(1000))), cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<ClassifiedAd>> GetActiveBrandModelCities(Guid brandId, Guid? brandModelId,
        CancellationToken cancellationToken = default)
    {
        var response = await _elasticClient.SearchAsync<ClassifiedAd>(search => search
            .Index(_indexName)
            .From(0)
            .Size(0)
            .Query(query => query.Bool(b => b.Must(
                    m => m.Term(t => t.Field("status").Value((int)ElasticClassifiedAdStatusType.Active)),
                    m => m.Term(t => t.Field("brand_id").Value(brandId)),
                    m => m.Term(t => t.Field("brand_model_id").Value(brandModelId))
                ))
            )
            .Aggregations(a => a
                .Terms("city_ids", t => t.Field("city_id").Size(100))), cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<ClassifiedAd>> GetAcceleratedClassifiedAdsByDate(
        DateTime dateTime,
        ElasticAcceleratePlace acceleratePlace,
        GetClassifiedAdsFilterModel filter,
        int pageIndex = 0,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        List<QueryContainer> queries =
        [
            new TermQuery
            {
                Field = "status",
                Value = (int)ElasticClassifiedAdStatusType.Active
            }
        ];

        if (filter is { SearchTerm: not null })
        {
            int.TryParse(filter.SearchTerm, out var number);
            queries.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Bool(b => b
                    .Should(s =>
                            s.MultiMatch(multiMatch => multiMatch
                                .Fields(fields => fields
                                    .Field("title")
                                    .Field("description")
                                    .Field("brand.name")
                                )
                                .Query(filter.SearchTerm)
                                .Type(TextQueryType.PhrasePrefix)),
                        s => s.Term(m => m.Field("classified_ad_number").Value(number)
                        )
                    )
                ));
        }

        queries.Add(
            new NestedQuery
            {
                Path = "accelerate_packages",
                Query = new BoolQuery
                {
                    Must = new List<QueryContainer>
                    {
                        new TermQuery
                        {
                            Field = "accelerate_packages.accelerate_place",
                            Value = (int)acceleratePlace
                        },
                        new TermQuery
                        {
                            Field = "accelerate_packages.status",
                            Value = (int)ElasticAcceleratePackageStatus.Active
                        },
                        new DateRangeQuery
                        {
                            Field = "accelerate_packages.end_date",
                            GreaterThanOrEqualTo = dateTime.ToString("o"),
                            Format = "strict_date_optional_time_nanos"
                        }
                    }
                }
            });


        if (filter is { CategoryId: not null })
        {
            queries.Add(new TermQuery
            {
                Field = "category_id",
                Value = filter.CategoryId.ToString()
            });
        }

        if (filter is { CategoryType: not null })
        {
            queries.Add(new TermQuery
            {
                Field = "category.category_type",
                Value = (int)filter.CategoryType
            });
        }

        if (filter is { BrandIds.Count: > 0 })
        {
            queries.Add(new TermsQuery
            {
                Field = "brand_id",
                Terms = filter.BrandIds.Select(x => x.ToString())
            });
        }

        if (filter is { BrandModelIds.Count: > 0 })
        {
            queries.Add(new TermsQuery
            {
                Field = "brand_model_id",
                Terms = filter.BrandModelIds.Select(x => x.ToString())
            });
        }

        if (filter is { VehicleTypeIds.Count: > 0 })
        {
            queries.Add(new TermsQuery
            {
                Field = "brand_model.vehicle_type.id",
                Terms = filter.VehicleTypeIds.Select(x => x.ToString())
            });
        }

        if (filter is { CityIds.Count: > 0 })
        {
            queries.Add(new TermsQuery
            {
                Field = "city_id",
                Terms = filter.CityIds.Select(x => x.ToString())
            });
        }

        if (filter is { TownIds.Count: > 0 })
        {
            queries.Add(new TermsQuery
            {
                Field = "town_id",
                Terms = filter.TownIds.Select(x => x.ToString())
            });
        }

        if (filter is { MinPrice: not null })
        {
            queries.Add(new NumericRangeQuery
            {
                Field = "price",
                GreaterThanOrEqualTo = (double)filter.MinPrice.Value
            });
        }

        if (filter is { MaxPrice: not null })
        {
            queries.Add(new NumericRangeQuery
            {
                Field = "price",
                LessThanOrEqualTo = (double)filter.MaxPrice.Value
            });
        }

        if (filter is { HasImage: true })
        {
            queries.Add(new BoolQuery
            {
                Must =
                [
                    new NestedQuery
                    {
                        Path = "media",
                        Query = new TermQuery
                        {
                            Field = "media.type",
                            Value = 0
                        }
                    }
                ]
            });
        }

        if (filter is { HasVideo: true })
        {
            queries.Add(new BoolQuery
            {
                Must =
                [
                    new NestedQuery
                    {
                        Path = "media",
                        Query = new TermQuery
                        {
                            Field = "media.type",
                            Value = 1
                        }
                    }
                ]
            });
        }

        if (filter is { HasEngineVideo: true })
        {
            queries.Add(new BoolQuery
            {
                Must =
                [
                    new NestedQuery
                    {
                        Path = "media",
                        Query = new TermQuery
                        {
                            Field = "media.type",
                            Value = 2
                        }
                    }
                ]
            });
        }

        if (filter.MetadataFilters is { Count: > 0 })
        {
            foreach (var currentFilter in filter.MetadataFilters)
            {
                if (currentFilter is { TypeSlug: not null })
                {
                    ConditionForMetadataSlugs(currentFilter, queries);
                }
                else
                {
                    ConditionForMetadataIds(currentFilter, queries);
                }
            }
        }

        var query = new BoolQuery
        {
            Must = queries
        };
        var sortProperty = acceleratePlace == ElasticAcceleratePlace.ShowInCategoryPage ? "view_counts.category_view_count" : "view_counts.brand_view_count";
        var sort = new SortDescriptor<ClassifiedAd>().Ascending(sortProperty);

        var response = await _elasticClient.SearchAsync<ClassifiedAd>(search => search
            .Index(_indexName)
            .Source(source => source.Excludes(fields => fields.Fields
                    (
                        "metadata",
                        "description",
                        "brand",
                        "brand_model",
                        "view_counts",
                        "category",
                        "town",
                        "price_history",
                        "publication_end_date"
                    )
                )
            )
            .From(pageIndex * pageSize)
            .Size(pageSize)
            .Sort(_ => sort)
            .Query(_ => query), cancellationToken);
        return response;
    }

    public async Task<ISearchResponse<ClassifiedAd>> GetAcceleratedClassifiedAdsForDiscovery(int pageIndex = 0, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var query = new BoolQuery
        {
            Must =
            [
                new TermQuery
                {
                    Field = "status",
                    Value = (int)ElasticClassifiedAdStatusType.Active
                },
                new ExistsQuery
                {
                    Field = "approved_at"
                },
                new NestedQuery
                {
                    Path = "accelerate_packages",
                    Query = new BoolQuery
                    {
                        Must =
                        [
                            new TermQuery
                            {
                                Field = "accelerate_packages.accelerate_place",
                                Value = (int)ElasticAcceleratePlace.ShowInExplore,
                            },
                            new TermQuery
                            {
                                Field = "accelerate_packages.status",
                                Value = (int)ElasticAcceleratePackageStatus.Active
                            },
                            new DateRangeQuery
                            {
                                Field = "accelerate_packages.end_date",
                                GreaterThanOrEqualTo = DateTime.UtcNow.ToString("o"),
                                Format = "strict_date_optional_time_nanos"
                            }
                        ]
                    }
                }
            ]
        };

        var sort = new SortDescriptor<ClassifiedAd>().Ascending(ad => ad.ViewCounts.ExploreViewCount);

        var response = await _elasticClient.SearchAsync<ClassifiedAd>(search => search
            .Index(_indexName)
            .Source(source => source.Excludes(fields => fields.Fields
                    (
                        "metadata",
                        "description",
                        "brand",
                        "brand_model",
                        "view_counts",
                        "category",
                        "town",
                        "price_history",
                        "publication_end_date"
                    )
                )
            )
            .From(pageIndex * pageSize)
            .Size(pageSize)
            .Sort(_ => sort)
            .Query(_ => query), cancellationToken);
        return response;
    }

    private static void ConditionForMetadataIds(GetFilteredClassifiedAdsRequestMetadata f,
        List<QueryContainer> mustContainers)
    {
        if (f is { MetadataValueIds: not null, NumericMinValue: null, NumericMaxValue: null })
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Nested(n => n
                    .Path("metadata")
                    .Query(q =>
                        q.Bool(b => b
                            .Must(
                                m => m.Term(t => t.Field("metadata.metadata_type_id").Value(f.MetadataTypeId)),
                                m => m.Terms(t =>
                                    t.Field("metadata.metadata_value_id")
                                        .Terms(f.MetadataValueIds.Select(x => x.ToString())))
                            )
                        )
                    )
                )
            );
        }
        else if (f is { NumericMinValue: not null, NumericMaxValue: null })
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Nested(n => n
                    .Path("metadata")
                    .Query(q =>
                        q.Bool(b => b
                            .Must(
                                m => m.Term(t => t.Field("metadata.metadata_type_id").Value(f.MetadataTypeId)),
                                m => m.LongRange(r =>
                                    r.Field("metadata.metadata_numeric_value")
                                        .GreaterThanOrEquals(f.NumericMinValue.Value)))
                        )
                    )
                )
            );
        }
        else if (f is { NumericMinValue: null, NumericMaxValue: not null })
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Nested(n => n
                    .Path("metadata")
                    .Query(q =>
                        q.Bool(b => b
                            .Must(
                                m => m.Term(t => t.Field("metadata.metadata_type_id").Value(f.MetadataTypeId)),
                                m => m.LongRange(r =>
                                    r.Field("metadata.metadata_numeric_value")
                                        .LessThanOrEquals(f.NumericMaxValue.Value)))
                        )
                    )
                )
            );
        }
        else if (f is { NumericMinValue: not null, NumericMaxValue: not null })
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Nested(n => n
                    .Path("metadata")
                    .Query(q =>
                        q.Bool(b => b
                            .Must(
                                m => m.Term(t => t.Field("metadata.metadata_type_id").Value(f.MetadataTypeId)),
                                m => m.LongRange(r => r.Field("metadata.metadata_numeric_value")
                                    .GreaterThanOrEquals(f.NumericMinValue.Value)
                                    .LessThanOrEquals(f.NumericMaxValue.Value)))
                        )
                    )
                )
            );
        }
    }

    private static void ConditionForMetadataSlugs(GetFilteredClassifiedAdsRequestMetadata f,
        List<QueryContainer> mustContainers)
    {
        if (f is { MetadataValueSlugs: not null, NumericMinValue: null, NumericMaxValue: null })
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Nested(n => n
                    .Path("metadata")
                    .Query(q =>
                        q.Bool(b => b
                            .Must(
                                m => m.Term(t => t.Field("metadata.type-slug").Value(f.TypeSlug)),
                                m => m.Terms(t =>
                                    t.Field("metadata.value-slug")
                                        .Terms(f.MetadataValueSlugs.Select(x => x.ToString())))
                            )
                        )
                    )
                )
            );
        }
        else if (f is { NumericMinValue: not null, NumericMaxValue: null })
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Nested(n => n
                    .Path("metadata")
                    .Query(q =>
                        q.Bool(b => b
                            .Must(
                                m => m.Term(t => t.Field("metadata.type-slug").Value(f.TypeSlug)),
                                m => m.LongRange(r => r.Field("metadata.metadata_numeric_value")
                                    .GreaterThanOrEquals(f.NumericMinValue.Value))
                            )
                        )
                    )
                )
            );
        }
        else if (f is { NumericMinValue: null, NumericMaxValue: not null })
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Nested(n => n
                    .Path("metadata")
                    .Query(q =>
                        q.Bool(b => b
                            .Must(
                                m => m.Term(t => t.Field("metadata.type-slug").Value(f.TypeSlug)),
                                m => m.LongRange(r => r.Field("metadata.metadata_numeric_value")
                                    .LessThanOrEquals(f.NumericMaxValue.Value))
                            )
                        )
                    )
                )
            );
        }
        else if (f is { NumericMinValue: not null, NumericMaxValue: not null })
        {
            mustContainers.Add(new QueryContainerDescriptor<ClassifiedAd>()
                .Nested(n => n
                    .Path("metadata")
                    .Query(q =>
                        q.Bool(b => b
                            .Must(
                                m => m.Term(t => t.Field("metadata.type-slug").Value(f.TypeSlug)),
                                m => m.LongRange(r => r.Field("metadata.metadata_numeric_value")
                                    .GreaterThanOrEquals(f.NumericMinValue.Value)
                                    .LessThanOrEquals(f.NumericMaxValue.Value))
                            )
                        )
                    )
                )
            );
        }
    }
}