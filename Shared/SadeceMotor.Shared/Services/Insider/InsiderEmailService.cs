using Microsoft.Extensions.Configuration;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services.Insider.Models;

namespace SadeceMotor.Shared.Services.Insider;

public class InsiderEmailService(IInsiderClient insiderClient, IConfiguration configuration) : IEmailService
{
    private readonly string _apiKey = configuration.GetValue<string>("Services:Insider:Email:ApiKey");
    private readonly string _fromName = configuration.GetValue<string>("Services:Insider:Email:FromName");
    private readonly string _fromEmail = configuration.GetValue<string>("Services:Insider:Email:FromAddress");
    
    public async Task SendAsync(EmailData email, CancellationToken cancellationToken = default)
    {
        if(string.IsNullOrEmpty(_apiKey))
        {
            throw new Exception("Insider email api key is not set in configuration");
        }
        
        if(string.IsNullOrEmpty(_fromEmail) || string.IsNullOrEmpty(_fromName))
        {
            throw new Exception("Insider email from email or name is not set in configuration");
        }
        
        var request = new InsiderEmailRequest()
        {
            Subject = email.Subject,
            Tos = new List<To>
            {
                new To
                {
                    Name = email.ToFullName,
                    Email = email.ToEmail
                }
            },
            From = new From
            {
                Name = _fromName,
                Email = _fromEmail
            },
            Content =
            [
                new Content
                {
                    Type = InsiderConstants.EmailBodyType,
                    Value = email.HtmlBody
                }
            ],
            DynamicFields = email.DynamicFields
        };

        await insiderClient.SendEmailAsync(_apiKey, request);
    }
}