using ClassifiedAds.Data.ElasticSearch.Abstractions;
using Nest;

namespace ClassifiedAds.Data.ElasticSearch.Entities;

public class City : BaseEntity<Guid>
{
    [PropertyName("name")] public string? Name { get; set; }
    [Keyword(Name = "slug")] public string? Slug { get; set; }
}