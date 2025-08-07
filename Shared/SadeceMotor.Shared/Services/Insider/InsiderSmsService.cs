using System.Text;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Services.Insider.Models;

namespace SadeceMotor.Shared.Services.Insider;

public class InsiderSmsService(HttpClient httpClient, IConfiguration configuration) : ISmsService
{
    public async Task SendAsync(string to, string body, CancellationToken cancellationToken = default)
    {
        var smsRequest = new InsiderSmsRequest
        {
            To = to,
            Content = body
        };

        var payload = new HttpRequestMessage(HttpMethod.Post, "https://sms.useinsider.com/v1/send")
        {
            Content = new StringContent(JsonConvert.SerializeObject(smsRequest), Encoding.UTF8, "application/json"),
            Headers =
            {
                {
                    "X-INS-AUTH-KEY", configuration["Services:Insider:Sms:ApiKey"]
                }
            }
        };
        
        await httpClient.SendAsync(payload, cancellationToken);
    }
}