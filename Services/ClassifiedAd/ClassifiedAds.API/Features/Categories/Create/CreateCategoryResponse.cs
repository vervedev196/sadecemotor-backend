namespace ClassifiedAds.API.Features.Categories.Create;

public class CreateCategoryResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public Guid? ParentCategoryId { get; set; } 
    public string ImageUrl { get; set; } 
    public bool BigCoverPhoto { get; set; } 
    public int Order { get; set; } 
}