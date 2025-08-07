namespace ClassifiedAds.API.Features.BrandModels.Search;

public class SearchBrandModelsResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Slug { get; set; }
    public string BrandName { get;  set; }
    public string VehicleTypeName { get; set; }
    public string ImageUrl { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedUtc { get; set; }
}