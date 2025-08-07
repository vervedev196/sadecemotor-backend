using ClassifiedAds.Data.Relational.Enums;

namespace ClassifiedAds.API.Features.Categories.GetAll;

public class GetAllCategoriesResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public Guid? ParentCategoryId { get; set; } 
    public string ImageUrl { get; set; } 
    public bool BigCoverPhoto { get; set; } 
    public string Slug { get; set; } 
    public CategoryType CategoryType { get; set; }
    public bool HasChild { get; set; }
}