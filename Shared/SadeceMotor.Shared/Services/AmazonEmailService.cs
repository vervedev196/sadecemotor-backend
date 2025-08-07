using Microsoft.Extensions.Configuration;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace SadeceMotor.Shared.Services;

public class AmazonEmailService(IConfiguration configuration) : IEmailService
{
    private readonly string? _host = configuration.GetValue<string>("AWS:Ses:Host");
    private readonly string? _userName = configuration.GetValue<string>("AWS:Ses:Username");
    private readonly string? _password = configuration.GetValue<string>("AWS:Ses:Password");
    private readonly string? _displayName = configuration.GetValue<string>("AWS:Ses:DisplayName");
    private readonly string? _emailAddress = configuration.GetValue<string>("AWS:Ses:FromAddress");
    private const int Port = 587;

    public async Task SendAsync(EmailData emailData, CancellationToken cancellationToken = default)
    {
        var builder = new BodyBuilder
        {
            HtmlBody = emailData.HtmlBody
        };
        var email = new MimeMessage();
        email.From.Add(new MailboxAddress(_displayName, _emailAddress));
        email.To.Add(MailboxAddress.Parse(emailData.ToEmail));
        email.Subject = emailData.Subject;
        email.Body = builder.ToMessageBody();
        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(_host, Port, SecureSocketOptions.StartTls, cancellationToken);
        await smtp.AuthenticateAsync(_userName, _password, cancellationToken);
        await smtp.SendAsync(email, cancellationToken);
        await smtp.DisconnectAsync(true, cancellationToken);
    }
}