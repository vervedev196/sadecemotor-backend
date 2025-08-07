namespace SadeceMotor.Shared.Interfaces;

public interface ISmsService
{
    Task SendAsync(string to, string body, CancellationToken cancellationToken = default);
}