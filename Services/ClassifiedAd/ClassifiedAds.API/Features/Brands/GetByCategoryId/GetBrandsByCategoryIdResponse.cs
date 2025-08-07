namespace ClassifiedAds.API.Features.Brands.GetByCategoryId;

public class GetBrandsByCategoryIdResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Slug { get; set; }
    public string ImageUrl { get; set; }
}