using ClassifiedAds.Data.ElasticSearch.Abstractions;
using Nest;

namespace ClassifiedAds.Data.ElasticSearch.Entities;

public class Brand : BaseEntity<Guid>
{
    [PropertyName("name")] public string? Name { get; set; }
    [PropertyName("slug")] public string? Slug { get; set; }
    [PropertyName("image_url")] public string? ImageUrl { get; set; }
}