namespace SadeceMotor.Shared.Interfaces;

public interface IPushService
{
    Task SendAsync(string email, string title, string message, string url, CancellationToken cancellationToken = default);
}