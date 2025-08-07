using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class ClassifiedAdMedia : Entity
{
    public Guid ClassifiedAdMediaId { get; protected set; }
    public Guid ClassifiedAdId { get; protected set; }
    public bool IsCover { get; protected set; }
    public int Order { get; protected set; }
    public string Url { get; protected set; }
    public string? OriginalUrl { get; protected set; }
    public ClassifiedAdMediaType MediaType { get; protected set; }
    public virtual ClassifiedAd ClassifiedAd { get; protected set; }

    private ClassifiedAdMedia()
    {
    }

    public ClassifiedAdMedia(Guid classifiedAdId, bool isCover, int order, string url, ClassifiedAdMediaType type,
        string createdBy)
    {
        ClassifiedAdMediaId = Guid.NewGuid();
        ClassifiedAdId = classifiedAdId;
        IsCover = isCover;
        Order = order;
        Url = url;
        MediaType = type;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }
    
    public ClassifiedAdMedia(Guid classifiedAdId, bool isCover, int order, string url, string originalUrl, ClassifiedAdMediaType type,
        string createdBy)
    {
        ClassifiedAdMediaId = Guid.NewGuid();
        ClassifiedAdId = classifiedAdId;
        IsCover = isCover;
        Order = order;
        Url = url;
        OriginalUrl = originalUrl;
        MediaType = type;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public void Update(bool isCover, int order, ClassifiedAdMediaType type, string modifiedBy)
    {
        IsCover = isCover;
        Order = order;
        MediaType = type;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void Update(bool isCover, int order, ClassifiedAdMediaType type, string modifiedBy, string? deletedBy)
    {
        IsCover = isCover;
        Order = order;
        MediaType = type;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;

        if (deletedBy != null)
        {
            Delete(deletedBy);
        }
    }

    public void SetIsCover(bool isCover)
    {
        IsCover = isCover;
    }

    public void Delete(string deletedBy)
    {
        IsCover = false;
        DeletedBy = deletedBy;
        DeletedUtc = DateTime.UtcNow;
    }

    public void UpdateMediaUrl(string mediaUrl)
    {
        Url = mediaUrl;
    }
    public void UpdateMediaUrl(string mediaUrl, string originalMediaUrl)
    {
        Url = mediaUrl;
        OriginalUrl = originalMediaUrl;
    }
}