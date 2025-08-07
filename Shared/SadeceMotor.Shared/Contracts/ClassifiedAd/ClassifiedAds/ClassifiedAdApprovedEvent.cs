using SadeceMotor.Shared.Contracts.Notification;
using SadeceMotor.Shared.Enums;

namespace SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;

public record ClassifiedAdApprovedEvent(
    NotificationType NotificationType,
    Guid ClassifiedAdId,
    Guid AccountId,
    List<string> AccelerateKeys) : INotificationBaseEvent
{
}

public record ClassifiedAdEsSeedEvent(
    Guid ClassifiedAdId)
{
}