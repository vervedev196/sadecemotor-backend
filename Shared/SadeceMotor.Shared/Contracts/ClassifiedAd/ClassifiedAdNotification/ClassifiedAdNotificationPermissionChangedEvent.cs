namespace SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAdNotification;

public record ClassifiedAdNotificationPermissionChangedEvent(
    Guid ClassifiedAdId,
    Guid AccountId,
    bool EmailNotification,
    bool MobilePushNotification,
    bool HasPriceLimit,
    decimal? PriceLimit,
    bool IsEnabled);