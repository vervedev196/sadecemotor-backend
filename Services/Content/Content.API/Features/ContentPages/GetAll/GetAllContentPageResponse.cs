using Content.API.Enums;

namespace Content.API.Features.ContentPages.GetAll;

public class GetAllContentPageResponse
{
    public Guid Id { get; set; }
    public ContentPageType PageType { get; set; }
    public ContentPageStatusType Status { get; set; }
}