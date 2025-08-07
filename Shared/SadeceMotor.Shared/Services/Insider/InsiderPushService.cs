using Microsoft.Extensions.Configuration;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Services.Insider.Models;

namespace SadeceMotor.Shared.Services.Insider;

public class InsiderPushService(IConfiguration configuration, IInsiderClient insiderClient) : IPushService
{
    public async Task SendAsync(string email, string title, string message, string url, CancellationToken cancellationToken = default)
    {
        var apiKey = configuration.GetValue<string>("Services:Insider:Push:ApiKey");
        var schemaUrl = configuration.GetValue<string>("Services:Notification:SchemaUrl");
        var baseUrl = configuration.GetValue<string>("Services:Notification:BaseUrl");

        var request = new InsiderPushRequest()
        {
            ApiKey = apiKey,
            ReportAttributes =
            [
                "INSIDER.email",
                "INSIDER.language",
                "INSIDER.insider_id",
                "INSIDER.environment",
                "INSIDER.device_token",
                "INSIDER.udid"
            ],
            Notifications = new List<Notification>
            {
                new Notification
                {
                    Identifiers = new Identifiers
                    {
                        InsiderEmail = email
                    },
                    CampId = 1,
                    CampName = "Sadece Motor",
                    Title = title,
                    Message = message,
                    ImageUrl = "https://your_image_url.jpg",
                    Ttl = 1,
                    CheckOptin = true,
                    Android = new Android
                    {
                        ThreadId = 1,
                        Sound = "sound_check",
                        DeepLink = new DeepLink
                        {
                            SchemeLink = $"{schemaUrl}{baseUrl}{url}",
                            Link = $"{ApiConfiguration.WebUrl}{url}"
                        }
                    },
                    Ios = new Ios
                    {
                        ThreadId = 1,
                        Badge = 1,
                        Sound = "sound_check",
                        DeepLink = new DeepLink
                        {
                            InsDlUrlScheme = $"{schemaUrl}{baseUrl}{url}",
                            Link = $"{ApiConfiguration.WebUrl}{url}"
                        }
                    }
                }
            }
        };

        var result = await insiderClient.SendMobilePushAsync(request);
    }
}