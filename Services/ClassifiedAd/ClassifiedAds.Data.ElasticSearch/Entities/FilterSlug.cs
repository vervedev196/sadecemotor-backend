using ClassifiedAds.Data.ElasticSearch.Abstractions;
using ClassifiedAds.Data.ElasticSearch.Constants;
using Nest;

namespace ClassifiedAds.Data.ElasticSearch.Entities;

[ElasticsearchType(RelationName = EntityConstants.ClassifiedAdFilterSlug)]
public class FilterSlug : BaseEntity<string>
{
    [Keyword(Name = "slug")] public string? Slug { get; set; }
    [Keyword(Name = "brand_id")] public Guid? BrandId { get; set; }
    [Keyword(Name = "brand_model_id")] public Guid? BrandModelId { get; set; }
    [Keyword(Name = "category_id")] public Guid CategoryId { get; set; }
}