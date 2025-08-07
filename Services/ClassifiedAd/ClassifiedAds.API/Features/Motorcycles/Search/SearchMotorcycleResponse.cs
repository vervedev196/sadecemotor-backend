using ClassifiedAds.Data.Relational.Enums;

namespace ClassifiedAds.API.Features.Motorcycles.Search;

public class SearchMotorcycleResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public Guid BrandId { get; set; }
    public string BrandName { get; set; }
    public string BrandModelName { get; set; }
    public Guid BrandModelId { get; set; }
    public string Slug { get; set; } 
}