using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.BlogCategories.Create;

public class CreateBlogCategoryRequest : IRequest<Response<CreateBlogCategoryResponse>>
{
    public Guid? ParentBlogCategoryId { get; set; }
    public string Name { get; set; }
    [JsonIgnore] public string CreatedBy { get; set; }
}