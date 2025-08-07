using ClassifiedAds.Data.Relational.Enums;

namespace ClassifiedAds.API.Features.Categories.GetById;

public class GetCategoriesByParentIdResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public Guid? ParentCategoryId { get; set; } 
    public string ImageUrl { get; set; } 
    public string Slug { get; set; } 
    public CategoryType CategoryType { get; set; }
    public bool HasChild { get; set; }
}