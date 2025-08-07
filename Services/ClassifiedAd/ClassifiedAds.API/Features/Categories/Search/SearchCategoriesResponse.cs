using ClassifiedAds.Data.Relational.Enums;

namespace ClassifiedAds.API.Features.Categories.Search;

public class SearchCategoriesResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; } 
    public bool BigCoverPhoto { get; set; } 
    public string Slug { get; set; } 
    public int Order { get; set; } 
}