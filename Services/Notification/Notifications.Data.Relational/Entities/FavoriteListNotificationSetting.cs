using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Notifications.Data.Relational.Entities;

public class FavoriteListNotificationSetting : Entity
{
    public Guid FavoriteListingNotificationSettingId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public Guid FavoriteListId { get; protected set; }
    public bool EmailNotification { get; protected set; }
    public bool PushNotification { get; protected set; }

    public virtual ICollection<FavoriteListClassifiedAd> ClassifiedAds { get; protected set; }

    private FavoriteListNotificationSetting() { }
    
    public FavoriteListNotificationSetting(Guid accountId, Guid favoriteListId, bool emailNotification, bool pushNotification)
    {
        FavoriteListingNotificationSettingId = Guid.NewGuid();
        AccountId = accountId;
        FavoriteListId = favoriteListId;
        EmailNotification = emailNotification;
        PushNotification = pushNotification;
    }
    
    public void Update(bool emailNotification, bool pushNotification)
    {
        EmailNotification = emailNotification;
        PushNotification = pushNotification;
    }
}