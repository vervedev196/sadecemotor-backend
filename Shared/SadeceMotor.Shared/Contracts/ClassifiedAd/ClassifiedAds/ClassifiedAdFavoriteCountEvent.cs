using SadeceMotor.Shared.Contracts.Notification;
using SadeceMotor.Shared.Enums;

namespace SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;

public record ClassifiedAdFavoriteCountEvent(
    NotificationType NotificationType,
    Guid ClassifiedAdId,
    Guid AccountId,
    int Count) : INotificationBaseEvent{}