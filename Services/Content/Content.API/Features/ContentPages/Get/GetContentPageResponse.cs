using Content.API.Enums;

namespace Content.API.Features.ContentPages.Get;

public class GetContentPageResponse
{
    public Guid Id { get; set; }
    public ContentPageType PageType { get; set; }
    public ContentPageStatusType Status { get; set; }
    public string? Title { get; set; }
    public string? ShortDescription { get; set; }
    public string LongDesription { get; set; }
    public string Slug { get; set; }
}