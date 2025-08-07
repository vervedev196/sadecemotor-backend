using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class ClassifiedAdEditMedia : Entity
{
    public Guid ClassifiedAdEditMediaId { get; protected set; }
    public Guid ClassifiedAdMediaId { get; protected set; }
    public Guid ClassifiedAdEditId { get; protected set; }
    public Guid ClassifiedAdId { get; protected set; }
    public bool IsCover { get; protected set; }
    public int Order { get; protected set; }
    public string Url { get; protected set; }
    public string? OriginalUrl { get; protected set; }
    public ClassifiedAdMediaType MediaType { get; protected set; }
    public virtual ClassifiedAd ClassifiedAd { get; protected set; }

    private ClassifiedAdEditMedia()
    {
    }

    public ClassifiedAdEditMedia(Guid classifiedAdMediaId, Guid classifiedAdEditId, Guid classifiedAdId, bool isCover, int order, string url, ClassifiedAdMediaType type,
        string createdBy)
    {
        ClassifiedAdEditMediaId = Guid.NewGuid();
        ClassifiedAdMediaId = classifiedAdMediaId;
        ClassifiedAdEditId = classifiedAdEditId;
        ClassifiedAdId = classifiedAdId;
        IsCover = isCover;
        Order = order;
        Url = url;
        MediaType = type;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }
    
    public ClassifiedAdEditMedia(Guid classifiedAdMediaId, Guid classifiedAdEditId, Guid classifiedAdId, bool isCover, int order, string url, string originalUrl, ClassifiedAdMediaType type,
        string createdBy)
    {
        ClassifiedAdEditMediaId = Guid.NewGuid();
        ClassifiedAdMediaId = classifiedAdMediaId;
        ClassifiedAdEditId = classifiedAdEditId;
        ClassifiedAdId = classifiedAdId;
        IsCover = isCover;
        Order = order;
        Url = url;
        OriginalUrl = originalUrl;
        MediaType = type;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }
    
    public ClassifiedAdEditMedia(Guid classifiedAdEditId, Guid classifiedAdId, bool isCover, int? order, string url, string originaUrl, ClassifiedAdMediaType type,
        string createdBy)
    {
        ClassifiedAdEditMediaId = Guid.NewGuid();
        ClassifiedAdMediaId = Guid.NewGuid();
        ClassifiedAdEditId = classifiedAdEditId;
        ClassifiedAdId = classifiedAdId;
        IsCover = isCover;
        if(order != null) Order = order.Value;
        Url = url;
        OriginalUrl = originaUrl;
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
    
    public void SetIsCover(bool isCover)
    {
        IsCover = isCover;
    }
    
    public void Delete(string deletedBy)
    {
        DeletedBy = deletedBy;
    }
    public void DeleteFromMedia(string deletedBy)
    {
        DeletedBy = deletedBy;
        DeletedUtc = DateTime.UtcNow;
    }
    public void UpdateImageUrl(string url, string originalUrl,string modifiedBy)
    {
        Url = url;
        OriginalUrl = originalUrl;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
}