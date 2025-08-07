using System.Net;
using System.Text;
using Microsoft.Net.Http.Headers;
using Newtonsoft.Json;
using SadeceMotor.Shared.Services.Insider.Models;

namespace SadeceMotor.Shared.Services.Insider;

public interface IInsiderClient
{
    Task<InsiderPushResponse> SendMobilePushAsync(InsiderPushRequest request);
    Task<InsiderEmailResponse> SendEmailAsync(string apiKey, InsiderEmailRequest request);

}

public sealed class InsiderClient : IInsiderClient
{
    private readonly HttpClient _httpClient;

    public InsiderClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.DefaultRequestHeaders.Add(HeaderNames.Accept, "application/json");
    }

    public async Task<InsiderPushResponse> SendMobilePushAsync(InsiderPushRequest request)
    {
        var response = await _httpClient.PostAsync("https://mobile.useinsider.com/api/v2/notification/user", new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json"));
        response.EnsureSuccessStatusCode();

        var result = JsonConvert.DeserializeObject<InsiderPushResponse>(await response.Content.ReadAsStringAsync());
        
        if(result?.Successes is { Count: 0 })
            throw new Exception($"Failed to send push notification '{result.Message ?? ""}' for {string.Join(",", request.Notifications.Select(s => s.Identifiers.InsiderEmail).ToList())}");

        return result;
    }
    
    public async Task<InsiderEmailResponse> SendEmailAsync(string apiKey, InsiderEmailRequest request)
    {
        if (!_httpClient.DefaultRequestHeaders.Contains("X-INS-AUTH-KEY"))
        {
            _httpClient.DefaultRequestHeaders.Add("X-INS-AUTH-KEY", apiKey);    
        }
        
        var response = await _httpClient.PostAsync("https://mail.useinsider.com/mail/v1/send", new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json"));
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(
                $"Failed to send email for {string.Join(",", request.Tos.Select(s => s.Email).ToList())} error: {error}");
        }

        var result = JsonConvert.DeserializeObject<InsiderEmailResponse>(await response.Content.ReadAsStringAsync());
        return result;
    }
}