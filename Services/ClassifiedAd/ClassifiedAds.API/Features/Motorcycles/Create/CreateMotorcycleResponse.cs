namespace ClassifiedAds.API.Features.Motorcycles.Create;

public class CreateMotorcycleResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Slug { get; set; }
    public Guid BrandId { get; set; }
    public Guid BrandModelId { get; set; }
}