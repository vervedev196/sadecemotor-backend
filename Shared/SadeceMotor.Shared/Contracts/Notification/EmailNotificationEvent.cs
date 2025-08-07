namespace SadeceMotor.Shared.Contracts.Notification;

public record EmailNotificationEvent(
    string Email,
    string Title,
    string? Body = null,
    string? Icon = null,
    string? Url = null,
    INotificationData? Data = null) : IEmailNotificationEvent
{
}

public record PushNotificationEvent(
    string DeviceId,
    string Title,
    string? Body = null,
    string? Icon = null,
    string? Url = null,
    INotificationData? Data = null) : IPushNotificationEvent
{
}