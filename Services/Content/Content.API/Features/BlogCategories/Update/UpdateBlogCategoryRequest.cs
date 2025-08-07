using MediatR;
using Newtonsoft.Json;

namespace Content.API.Features.BlogCategories.Update;

public class UpdateBlogCategoryRequest : IRequest
{
    [JsonIgnore] public Guid BlogCategoryId { get; set; } 
    public Guid? ParentBlogCategoryId { get; set; }
    public string Name { get; set; }
    [JsonIgnore] public string ModifiedBy { get; set; }
}