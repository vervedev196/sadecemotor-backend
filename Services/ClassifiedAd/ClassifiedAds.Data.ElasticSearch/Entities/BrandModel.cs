using ClassifiedAds.Data.ElasticSearch.Abstractions;
using Nest;

namespace ClassifiedAds.Data.ElasticSearch.Entities;

public class BrandModel : BaseEntity<Guid>
{
    [PropertyName("name")] public string? Name { get; set; }
    [PropertyName("image_url")] public string? ImageUrl { get; set; }
    [Object(Name = "vehicle_type")] public VehicleType? VehicleType { get; set; }
    [PropertyName("slug")] public string? Slug { get; set; }
}