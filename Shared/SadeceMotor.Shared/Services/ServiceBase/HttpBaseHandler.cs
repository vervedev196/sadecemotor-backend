using System.Diagnostics;
using SadeceMotor.Shared.Interfaces;
using Serilog;

namespace SadeceMotor.Shared.Services.ServiceBase;

public abstract class HttpBaseHandler
{
    private readonly HttpClient _httpClient;
    private readonly IExternalCommunicationLogger _communicationLogger;
    private readonly CancellationToken _cancellationToken;

    protected abstract string BaseUrl { get; }
    protected abstract bool LogRequest { get; }
    

    protected HttpBaseHandler(IHttpClientFactory httpClientFactory, CancellationToken cancellationToken)
    {
        _httpClient = httpClientFactory.CreateClient();
        _cancellationToken = cancellationToken;
    }

    protected HttpBaseHandler(IHttpClientFactory httpClientFactory, IExternalCommunicationLogger communicationLogger, CancellationToken cancellationToken)
    {
        _httpClient = httpClientFactory.CreateClient();
        _communicationLogger = communicationLogger;
        _cancellationToken = cancellationToken;
    }

    protected async Task<HttpResponseMessage> ExecuteRequest(string url, HttpMethod httpMethod, HttpContent content, Dictionary<string, string> headers)
    {
        url = url.StartsWith('/') ? url : "/" + url;
        var uri = new Uri(BaseUrl + url);

        var httpRequestMessage = new HttpRequestMessage(httpMethod, uri) { Content = content };

        if (headers?.Count == 0)
        {
            _httpClient.DefaultRequestHeaders.Clear();

            foreach (var header in headers)
            {
                _httpClient.DefaultRequestHeaders.Add(header.Key, header.Value);
            }
        }

        if (_communicationLogger is null || LogRequest == false)
        {
            return await _httpClient.SendAsync(httpRequestMessage, _cancellationToken);
        }

        var timer = new Stopwatch();
        Exception exception = null!;
        HttpResponseMessage response = null!;
        try
        {
            timer.Start();
            response = await _httpClient.SendAsync(httpRequestMessage, _cancellationToken);
        }
        catch (Exception ex)
        {
            exception = ex;
        }
        finally
        {
            timer.Stop();
            await _communicationLogger.Log(httpRequestMessage, response, (int)timer.ElapsedMilliseconds, exception);
        }

        if (exception != null)
        {
            throw exception;
        }

        if (!response.IsSuccessStatusCode)
        {
            var responseContent = await response.Content.ReadAsStringAsync(_cancellationToken);
            var requestContentRaw = content is null ? "N/A" : await content.ReadAsStringAsync(_cancellationToken);

            Log.Warning("Fail on ExternalRequest. URL:{Uri}; Request:{RequestContentRaw} ; Response: {ResponseContent}", uri, requestContentRaw, responseContent);
            // _logService.LogWarning(
                // $"{response.StatusCode}({(int)response.StatusCode}) response from {BaseUrl}/{url} {Environment.NewLine}" +
                // $"Request Content: {requestContentRaw} {Environment.NewLine}" +
                // $"Response Content: {responseContent}");
        }

        return response;
    }
}
