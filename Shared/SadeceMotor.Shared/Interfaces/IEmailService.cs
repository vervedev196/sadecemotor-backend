using SadeceMotor.Shared.Models;

namespace SadeceMotor.Shared.Interfaces;

public interface IEmailService
{
    Task SendAsync(EmailData email, CancellationToken cancellationToken = default);
}