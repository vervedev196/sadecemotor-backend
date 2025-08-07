using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.MotorcycleComparisons.GetSummaryByMotorcycleModelIds;

public class GetSummaryByMotorcycleModelIdsResponse
{
    public Guid Id { get; set; }
    public Guid? VotedMotorcycleId { get; set; }
    public List<GetSummaryByMotorcyclesResponse> Motorcycles { get; set; }
}

public class GetSummaryByMotorcyclesResponse
{
    public Guid MotorcycleId { get; set; }
    public string BrandName { get; set; }
    public string BrandImageUrl { get; set; }
    public string ModelName { get; set; }
    public string BrandModelId { get; set; }
    public string VehicleTypeName { get; set; }
    public double? Rate { get; set; }
    public int? VoteCount { get; set; }
    public string ImageUrl { get; set; }
}