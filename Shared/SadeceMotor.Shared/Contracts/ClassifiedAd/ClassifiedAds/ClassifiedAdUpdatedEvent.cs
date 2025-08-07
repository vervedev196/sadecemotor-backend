using SadeceMotor.Shared.Contracts.Notification;
using SadeceMotor.Shared.Enums;

namespace SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;

public record ClassifiedAdUpdatedEvent(
    NotificationType NotificationType,
    Guid ClassifiedAdId,
    Guid AccountId) : INotificationBaseEvent;

public record ClassifiedAdPriceUpdatedEvent(
    NotificationType NotificationType,
    Guid ClassifiedAdId,
    Guid AccountId,
    decimal OldPrice,
    decimal NewPrice,
    string currency) : INotificationBaseEvent
{
}