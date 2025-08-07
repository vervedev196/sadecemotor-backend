using Content.API.Enums;
using MediatR;
using Newtonsoft.Json;

namespace Content.API.Features.ContentPages.Update;

public class UpdateContentPageRequest : IRequest
{
    [JsonIgnore] public Guid ContentPageId { get; set; }
    public ContentPageType PageType { get; set; }
    public ContentPageStatusType Status { get; set; }
    public string? Title { get; set; }
    public string? ShortDescription { get; set; }
    public string LongDesription { get; set; }
    public string Slug { get; set; }
    [JsonIgnore] public string ModifiedBy { get; set; }
}