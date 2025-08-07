using MediatR;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace Identity.API.Events.Account.Login;

public class LoginCodeRequestedEvent(string email, string firstName, string code) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
    public string Email { get; } = email;
    public string Code { get; } = code;
    public string FirstName { get; } = firstName;
}

public class SendLoginVerificationCodeEventHandler(
    ILogger<SendLoginVerificationCodeEventHandler> logger,
    IConfiguration configuration,
    IEmailService emailService) : INotificationHandler<LoginCodeRequestedEvent>
{
    public async Task Handle(LoginCodeRequestedEvent notification, CancellationToken cancellationToken)
    {
        logger.LogInformation("Login verification sending to {EmailAddress} with Validation Code {ValidationCode}", notification.Email, notification.Code);
        var path = GetPathByEnvironment();
        var htmlBody = await File.ReadAllTextAsync(path,cancellationToken);
        htmlBody = htmlBody.Replace("{code}", notification.Code).Replace("{first_name}", notification.FirstName);

        await emailService.SendAsync(new EmailData
        {
            Subject = "Sadece Motor OTP Şifresi",
            ToEmail = notification.Email,
            HtmlBody = htmlBody,
            ToFullName = notification.Email,
            DynamicFields = new Dictionary<string, string>()
        }, cancellationToken);

        logger.LogInformation("Login verification sent to {EmailAddress}", notification.Email);
    }

    private string GetPathByEnvironment()
    {
        var environment = configuration["ASPNETCORE_ENVIRONMENT"];
        return environment switch
        {
            "Production" => "Assets/EmailTemplates/Login/LoginVerificationProduction.html",
            "PreProduction" => "Assets/EmailTemplates/Login/LoginVerificationPreProduction.html",
            _ => "Assets/EmailTemplates/Login/LoginVerification.html"
        };
    }
}