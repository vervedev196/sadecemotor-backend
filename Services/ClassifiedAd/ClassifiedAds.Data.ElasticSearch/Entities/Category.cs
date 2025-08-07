using ClassifiedAds.Data.ElasticSearch.Abstractions;
using Nest;

namespace ClassifiedAds.Data.ElasticSearch.Entities;

public class Category : BaseEntity<Guid>
{
    [Number(NumberType.Integer, Name = "category_type")]
    public ElasticCategoryType CategoryType { get; set; }

    [PropertyName("name")] public string? Name { get; set; }
    [PropertyName("slug")] public string? Slug { get; set; }
    [Keyword(Name = "id")] public Guid? ParentId { get; set; }
}