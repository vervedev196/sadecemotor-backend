using SadeceMotor.Shared.Interfaces;

namespace Notifications.Data.Relational.Entities;

public class ClassifiedAdNotificationSetting : IEntity
{
    public Guid ClassifiedAdNotificationSettingId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public Guid ClassifiedAdId { get; protected set; }
    public bool EmailNotification { get; protected set; }
    public bool PushNotification { get; protected set; }
    public bool HasPriceLimit { get; protected set; }
    public decimal? PriceLimit { get; protected set; }
    public bool IsEnabled { get; protected set; }
    
    private ClassifiedAdNotificationSetting() { }
    
    public ClassifiedAdNotificationSetting(Guid classifiedAdId, Guid accountId, bool emailNotification, bool pushNotification, bool hasPriceLimit, decimal? priceLimit, bool isEnabled)
    {
        ClassifiedAdNotificationSettingId = Guid.NewGuid();
        AccountId = accountId;
        ClassifiedAdId = classifiedAdId;
        EmailNotification = emailNotification;
        PushNotification = pushNotification;
        HasPriceLimit = hasPriceLimit;
        PriceLimit = priceLimit;
        IsEnabled = isEnabled;
    }
    
    public void Update(bool emailNotification, bool pushNotification, bool hasPriceLimit, decimal? priceLimit, bool isEnabled)
    {
        EmailNotification = emailNotification;
        PushNotification = pushNotification;
        HasPriceLimit = hasPriceLimit;
        PriceLimit = priceLimit;
        IsEnabled = isEnabled;
    }
}