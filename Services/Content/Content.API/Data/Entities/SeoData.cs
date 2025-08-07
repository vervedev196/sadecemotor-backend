using Content.API.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Data.Entities;

public class SeoData : Entity
{
    public Guid SeoDataId { get; protected set; }
    public string Title { get; protected set; }
    public string ShortDescription { get; protected set; }
    public string LongDescription { get; protected set; }
    public SeoDataType SeoDataType { get; protected set; }
    public string? Slug { get; protected set; }

    private SeoData()
    {
    }

    public SeoData(Guid seoDataId, SeoDataType seoDataType, string title, string shortDescription, string slug, string longDescription)
    {
        SeoDataId = seoDataId;
        Title = title;
        ShortDescription = shortDescription;
        LongDescription = longDescription;
        SeoDataType = seoDataType;
        Slug = slug;
    }
}