using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Enums;

namespace SadeceMotor.Shared.Contracts.Notification;

public interface IEmailNotificationEvent : INotificationEvent
{
    string Email { get; }
}

public interface IPushNotificationEvent : INotificationEvent
{
    string DeviceId { get; }
}

public interface INotificationEvent
{
    string Title { get; }
    string? Body { get; }
    string? Icon { get; }
    string? Url { get; }
    INotificationData? Data { get; }
}

public interface INotificationBaseEvent
{
    NotificationType NotificationType { get; }
}

public interface INotificationData{}