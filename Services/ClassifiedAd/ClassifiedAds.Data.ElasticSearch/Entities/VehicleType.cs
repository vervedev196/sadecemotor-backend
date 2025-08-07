using ClassifiedAds.Data.ElasticSearch.Abstractions;
using Nest;

namespace ClassifiedAds.Data.ElasticSearch.Entities;

public class VehicleType : BaseEntity<Guid>
{
    [PropertyName("name")] public string? Name { get; set; }
    [PropertyName("image_url")] public string? ImageUrl { get; set; }
    [Keyword(Name = "slug")] public string Slug { get; set; }
}