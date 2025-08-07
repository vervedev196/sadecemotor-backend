namespace ClassifiedAds.API.Features.MotorcycleComparisons.GetAll;

public class GetAllMotorcycleComparisonsResponse
{
    public Guid Id { get; set; }
    public List<GetAllMotorcycleComparisonsMotorcycleResponse> Motorcycles { get; set; }
    public string Slug { get; set; }
}

public class GetAllMotorcycleComparisonsMotorcycleResponse
{
    public Guid MotorcycleId { get; set; }
    public string Brand { get; set; }
    public string BrandImageUrl { get; set; }
    public string Model { get; set; }
    public Guid BrandModelId { get; set; }
    public string ImageUrl { get; set; }
    public double Rate { get; set; }
    public int VoteCount { get; set; }
}