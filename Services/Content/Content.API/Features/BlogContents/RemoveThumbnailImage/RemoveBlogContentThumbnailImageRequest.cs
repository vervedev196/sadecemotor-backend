using MediatR;
using Newtonsoft.Json;

namespace Content.API.Features.BlogContents.RemoveThumbnailImage;

public class RemoveBlogContentThumbnailImageRequest(Guid blogContentId, string modifiedBy) : IRequest
{
    [JsonIgnore] public Guid BlogContentId { get; set; } = blogContentId;
    [JsonIgnore] public string ModifiedBy { get; set; } = modifiedBy;
}