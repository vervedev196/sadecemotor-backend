using ClassifiedAds.Data.ElasticSearch.Abstractions;
using Nest;

namespace ClassifiedAds.Data.ElasticSearch.Entities;

public class ClassifiedAdAcceleratePackage : BaseEntity<Guid>
{
    [Number(NumberType.Double, Name = "price")]
    public decimal Price { get; set; }

    [PropertyName("currency")] public string? Currency { get; set; }

    [Number(NumberType.Integer, Name = "accelerate_place")]
    public ElasticAcceleratePlace AcceleratePlace { get; set; }

    [Date(Name = "start_date")] public DateTime StartDate { get; set; }
    [Date(Name = "end_date")] public DateTime EndDate { get; set; }

    [Number(NumberType.Integer, Name = "status")]
    public ElasticAcceleratePackageStatus Status { get; set; }
}