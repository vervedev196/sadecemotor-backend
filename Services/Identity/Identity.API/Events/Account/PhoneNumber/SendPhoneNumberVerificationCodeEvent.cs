using MediatR;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Events.Account.PhoneNumber;

public class SendPhoneNumberVerificationCodeEvent(string firstName, string? phoneNumber, string verificationCode, string email) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
    public string? PhoneNumber { get; } = phoneNumber;
    public string VerificationCode { get; } = verificationCode;
    public string Email { get; } = email;
    public string? FirstName { get; } = firstName;
}

public class SendPhoneNumberVerificationCodeEventHandler(ILogger<SendPhoneNumberVerificationCodeEventHandler> logger, ISmsService smsService, IConfiguration configuration, IEmailService emailService)
    : INotificationHandler<SendPhoneNumberVerificationCodeEvent>
{
    public async Task Handle(SendPhoneNumberVerificationCodeEvent notification, CancellationToken cancellationToken)
    {
        logger.LogInformation("Phone Number verification sending to {PhoneNumber} with Validation Code {ValidationCode}", notification.PhoneNumber, notification.VerificationCode);

        var path = GetPathByEnvironment();
        var htmlBody = await File.ReadAllTextAsync(path,cancellationToken);
        htmlBody = htmlBody?.Replace("{code}", notification.VerificationCode).Replace("{first_name}", notification.FirstName);

        await smsService.SendAsync(notification.PhoneNumber, $"Telefon numarası onaylama kodu: {notification.VerificationCode}", cancellationToken);

        logger.LogInformation("Phone Number verification sent to {PhoneNumber}", notification.PhoneNumber);
    }

    private string GetPathByEnvironment()
    {
        var environment = configuration["ASPNETCORE_ENVIRONMENT"];
        return environment switch
        {
            "Production" => "Assets/EmailTemplates/PhoneNumber/PhoneConfirmationProduction.html",
            "PreProduction" => "Assets/EmailTemplates/PhoneNumber/PhoneConfirmationPreProduction.html",
            _ => "Assets/EmailTemplates/PhoneNumber/PhoneConfirmation.html"
        };
    }
}