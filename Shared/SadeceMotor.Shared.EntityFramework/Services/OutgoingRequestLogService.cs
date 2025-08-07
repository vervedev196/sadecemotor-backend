using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace SadeceMotor.Shared.EntityFramework.Services;

public class OutgoingRequestLogService<T>(IOutgoingLogRepository logRepository) : IExternalCommunicationLogger<T>
{
    private const int _bodyLimitSize = 100_000;

    public async Task Log(HttpRequestMessage request, HttpResponseMessage response, 
        int durationMs, Exception exception)
    {
        string requestBody = null;
        if (request.Content != null)
        {
            requestBody = await request.Content.ReadAsStringAsync();
        }

        await Log(request.RequestUri?.ToString(), request.Method.Method, requestBody, response, durationMs, exception);
    }
    
    public async Task Log(string uri, string method, string requestBody, HttpResponseMessage response, 
        int durationMs, Exception exception)
    {
        string responseBody = null;
        if (response != null)
        {
            if (response.Content.Headers?.ContentLength > _bodyLimitSize)
            {
                responseBody = $"Ignored (larger than {_bodyLimitSize} bytes)";
            }
            else
            {
                responseBody = await response.Content.ReadAsStringAsync();
            }
        }

        string errorMessage = null;
        if (exception != null)
        {
            errorMessage = exception.InnerException?.Message ?? exception.Message;
        }

        var responseHeaders = response?.Headers.ToString();


        var log = new OutgoingRequestLog(nameof(T), uri, method);
        log.SetRequest(requestBody);
        log.SetResponse(durationMs, (int?)response?.StatusCode, responseBody, errorMessage, responseHeaders);
        
        
        logRepository.Add(log);
        await logRepository.SaveAsync();
    }

}