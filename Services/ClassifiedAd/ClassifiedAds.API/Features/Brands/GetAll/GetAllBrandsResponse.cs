namespace ClassifiedAds.API.Features.Brands.GetAll;

public class GetAllBrandsResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Slug { get; set; }
    public string ImageUrl { get; set; }
    public string CategoryName { get; set; }
    public int? FeaturedOrder { get; set; }
}