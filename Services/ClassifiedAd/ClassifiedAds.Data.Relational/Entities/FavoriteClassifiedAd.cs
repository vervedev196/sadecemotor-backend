using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class FavoriteClassifiedAd : Entity
{
    public Guid FavoriteClassifiedAdId { get; protected set; }
    public Guid FavoriteClassifiedAdListId { get; protected set; }
    public Guid ClassifiedAdId { get; protected set; }
    
    public virtual ClassifiedAd ClassifiedAd { get; protected set; }
    public virtual FavoriteClassifiedAdList FavoriteClassifiedAdList { get; protected set; }
    
    private FavoriteClassifiedAd() { }

    public FavoriteClassifiedAd(Guid favoriteClassifiedAdListId, Guid classifiedAdId, string createdBy)
    {
        FavoriteClassifiedAdId = Guid.NewGuid();
        FavoriteClassifiedAdListId = favoriteClassifiedAdListId;
        ClassifiedAdId = classifiedAdId;
        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public void Delete(string deletedBy)
    {
        DeletedBy = deletedBy;
        DeletedUtc = DateTime.UtcNow;
    }
}