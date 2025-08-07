using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Polly;
using Polly.Retry;

namespace SadeceMotor.Shared.Messaging.JetIYS;

public class JetIYSCommunicationPermission(ILogger<JetIYSCommunicationPermission> logger, IConfiguration configuration, IHttpClientFactory httpClientFactory) : IJetIYSCommunicationPermission
{
    private readonly string? _username = configuration["JetIYS:UserName"];
    private readonly string? _password = configuration["JetIYS:Password"];
    private readonly string? _brand = configuration["JetIYS:Brand"];
    private const string ServiceUrl = "https://api.jetiys.com";
    private string? token = string.Empty;

    private async Task GetToken(CancellationToken cancellationToken = default)
    {
        using var client = httpClientFactory.CreateClient();
        var request = new AccessTokenRequest(_username, _password);
        var body = JsonConvert.SerializeObject(request);
        var payload = new StringContent(body, Encoding.UTF8, "application/json");
        const string url = $"{ServiceUrl}/oauth2/token";
        var response = await client.PostAsync(url, payload, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            var errorResult = JsonConvert.DeserializeObject<AccessTokenErrorResponse>(errorContent);
            logger.LogError("JetIYS token request failed. Error: {Error}, Description: {Description}", errorResult.Error, errorResult.ErrorDescription);
        }

        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        var result = JsonConvert.DeserializeObject<AccessTokenResponse>(content);
        token = result?.AccessToken;
    }

    public async Task<ConsentsResponse?> Register(ConsentsRequest consents, CancellationToken cancellationToken = default)
    {
        var pipeline = new ResiliencePipelineBuilder()
            .AddRetry(new RetryStrategyOptions
            {
                ShouldHandle = new PredicateBuilder().Handle<UnauthorizedException>(),
                MaxRetryAttempts = 3,
                Delay = TimeSpan.Zero,
                OnRetry = async args =>
                {
                    await GetToken(cancellationToken);
                    logger.LogWarning("JetIYS token request failed. Retrying...");
                }
            })
            .Build();
        var response = await pipeline.ExecuteAsync(async _ =>
        {
            var url = $"{ServiceUrl}/sps/{_brand}/brands/{_brand}/consents";
            using var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var body = JsonConvert.SerializeObject(consents);
            var payload = new StringContent(body, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, payload, cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                throw new UnauthorizedException("JetIYS token is invalid.");
            }

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                var errorResult = JsonConvert.DeserializeObject<GenericErrorResponse>(errorContent);

                throw new IysException(errorResult?.Errors?.FirstOrDefault()?.Message);
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var result = JsonConvert.DeserializeObject<ConsentsResponse>(content);

            return result;
        }, cancellationToken);

        return response;
    }

    public async Task<ConsentReportResponse?> GetReport(string referenceNumber, CancellationToken cancellationToken = default)
    {
        var pipeline = new ResiliencePipelineBuilder()
            .AddRetry(new RetryStrategyOptions
            {
                ShouldHandle = new PredicateBuilder().Handle<UnauthorizedException>(),
                MaxRetryAttempts = 3,
                Delay = TimeSpan.Zero,
                OnRetry = async args =>
                {
                    await GetToken(cancellationToken);
                    logger.LogWarning("JetIYS token request failed. Retrying...");
                }
            })
            .Build();
        var response = await pipeline.ExecuteAsync(async _ =>
        {
            var url = $"{ServiceUrl}/sps/{_brand}/brands/{_brand}/report/{referenceNumber}";
            using var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var response = await client.GetAsync(url, cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                throw new UnauthorizedException("JetIYS token is invalid.");
            }

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                var errorResult = JsonConvert.DeserializeObject<GenericErrorResponse>(errorContent);

                throw new IysException(errorResult?.Errors?.FirstOrDefault()?.Message);
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var result = JsonConvert.DeserializeObject<ConsentReportResponse>(content);

            return result;
        }, cancellationToken);

        return response;
    }
}