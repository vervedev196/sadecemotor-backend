using SadeceMotor.Shared.Contracts.Notification;
using SadeceMotor.Shared.Enums;

namespace SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;

public record ClassifiedAdRejectedEvent(
    NotificationType NotificationType,
    Guid ClassifiedAdId,
    Guid AccountId) : INotificationBaseEvent
{
}