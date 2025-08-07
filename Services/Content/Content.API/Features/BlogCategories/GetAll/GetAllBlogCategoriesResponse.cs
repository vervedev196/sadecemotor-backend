namespace Content.API.Features.BlogCategories.GetAll;

public class GetAllBlogCategoriesResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Slug { get; set; }
    public string? ImageUrl { get; set; }
}