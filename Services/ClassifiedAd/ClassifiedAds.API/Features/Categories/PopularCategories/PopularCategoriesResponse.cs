namespace ClassifiedAds.API.Features.Categories.PopularCategories;

public class PopularCategoriesResponse
{
    public Guid CategoryId { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
    public string Slug { get; set; }
}