namespace ClassifiedAds.API.Features.BrandModels.PopularModels;

public class PopularModelsResponse
{
    public Guid BrandId { get; set; }
    public Guid BrandModelId { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
    public string Slug { get; set; }
}