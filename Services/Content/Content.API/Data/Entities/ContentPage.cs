using Content.API.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Data.Entities;

public class ContentPage : Entity
{
    public Guid ContentPageId { get; protected set; }
    public ContentPageType PageType { get; set; }
    public ContentPageStatusType Status { get; set; }
    public string Title { get; protected set; }
    public string ShortDescription { get; protected set; }
    public string LongDesription { get; protected set; }
    public string Slug { get; protected set; }

    private ContentPage()
    {
    }

    public ContentPage(ContentPageType pageType, ContentPageStatusType status, string title, string shortDescription, string longDesription, string slug, string createBy)
    {
        ContentPageId = Guid.NewGuid();
        PageType = pageType;
        Status = status;
        ShortDescription = shortDescription;
        LongDesription = longDesription;
        Slug = slug;
        Title = title;

        CreatedUtc = DateTime.UtcNow;
        CreatedBy = createBy;
    }

    public void Update(ContentPageStatusType status, string shortDescription, string title, string longDesription, string slug, string modifiedBy)
    {
        Status = status;
        Title = title;
        ShortDescription = shortDescription;
        LongDesription = longDesription;
        Slug = slug;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
}