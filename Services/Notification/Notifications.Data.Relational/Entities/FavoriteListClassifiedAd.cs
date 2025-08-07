using SadeceMotor.Shared.Interfaces;

namespace Notifications.Data.Relational.Entities;

public class FavoriteListClassifiedAd : IEntity
{
    public Guid FavoriteListClassifiedAdId { get; protected set; }
    public Guid FavoriteListId { get; protected set; }
    public Guid ClassifiedAdId { get; protected set; }
    
    public virtual FavoriteListNotificationSetting FavoriteListNotificationSetting { get; protected set; }
    private FavoriteListClassifiedAd() { }
    
    public FavoriteListClassifiedAd(Guid favoriteListId, Guid classifiedAdId)
    {
        FavoriteListClassifiedAdId = Guid.NewGuid();
        FavoriteListId = favoriteListId;
        ClassifiedAdId = classifiedAdId;
    }
}