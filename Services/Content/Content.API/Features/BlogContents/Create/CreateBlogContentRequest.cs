using Content.API.Enums;
using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.BlogContents.Create;

public class CreateBlogContentRequest : IRequest<Response<CreateBlogContentResponse>>
{
    public Guid BlogCategoryId { get; set; }
    public Guid? AuthorId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Body { get; set; }
    public IFormFile? CoverImage { get; set; }
    public IFormFile? ThumbnailImage { get; set; }
    public BlogContentStatusType ContentStatus { get; set; }
    public string Slug { get; set; }
    public bool IsContentOfDay { get; set; }
    public bool Highlight { get; set; }
    public bool ShowOnMainPage { get; set; }
    [JsonIgnore] internal string CreatedBy { get; set; }
}