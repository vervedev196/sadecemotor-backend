using System.Net;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace SadeceMotor.Shared.Services.ServiceBase;

public abstract class RestRequestBaseHandler<T> : HttpBaseHandler
{
    protected RestRequestBaseHandler(IHttpClientFactory httpClient, IConfiguration configuration, CancellationToken cancellationToken) 
        : base(httpClient, cancellationToken)
    {
    }

    protected RestRequestBaseHandler(IHttpClientFactory httpClient, IExternalCommunicationLogger<T> communicationLogger, IConfiguration configuration, CancellationToken cancellationToken)
        : base(httpClient, communicationLogger, cancellationToken)
    {
    }

    protected Task<Response<TResponse>> GetAsync<TResponse>(string url, Dictionary<string, string>? headers = null)
        where TResponse : class
    {
        return RequestAsync<TResponse>(url, HttpMethod.Get, headers);
    }

    protected Task<Response<TResponse>> PostAsync<TResponse>(string url, Dictionary<string, string>? headers = null)
        where TResponse : class
    {
        return RequestAsync<TResponse>(url, HttpMethod.Post, headers);
    }

    protected Task<Response<TResponse>> PostJsonAsync<TPayload, TResponse>(string url, TPayload payload,
        Dictionary<string, string>? headers = null)
        where TResponse : class
        where TPayload : class
    {
        return RequestWithJsonPayloadAsync<TPayload, TResponse>(url, payload, HttpMethod.Post, headers);
    }
    
    
    protected Task<Response<TResponse>> PostFormDataAsync<TResponse>(string url, FormUrlEncodedContent payload,
        Dictionary<string, string>? headers = null)
        where TResponse : class
    {
        return ExecuteRequestAsync<TResponse>(url, HttpMethod.Post, payload, headers);
    }
    
    protected Task<Response<string>> PostFormDataAsync(string url, FormUrlEncodedContent payload,
        Dictionary<string, string>? headers = null)
    {
        return ExecuteDirectRequestAsync(url, HttpMethod.Post, payload, headers);
    }
    
    private Task<Response<TResponse>> RequestAsync<TResponse>(string url, HttpMethod httpMethod,
        Dictionary<string, string>? headers = null)
        where TResponse : class
    {
        return ExecuteRequestAsync<TResponse>(url, httpMethod, null, headers);
    }

    private Task<Response<TResponse>> RequestWithJsonPayloadAsync<TPayload, TResponse>(string url,
        TPayload payload, HttpMethod httpMethod, Dictionary<string, string>? headers = null)
        where TResponse : class
        where TPayload : class
    {
        return ExecuteRequestAsync<TResponse>(url, httpMethod, SerializationHelpers.CreateJsonStringContent(payload),
            headers);
    }

    private async Task<Response<TResponse>> ExecuteRequestAsync<TResponse>(string url, HttpMethod httpMethod,
        HttpContent? content = null, Dictionary<string, string>? headers = null)
        where TResponse : class
    {
        var response = await ExecuteRequest(url, httpMethod, content, headers);

        if (response.IsSuccessStatusCode)
        {
            var deserializedResponse = JsonConvert.DeserializeObject<TResponse>(await response.Content.ReadAsStringAsync());
            return new Response<TResponse>(deserializedResponse);
        }

        var responseContent = await response.Content.ReadAsStringAsync();

        var errorCode = (int)response.StatusCode;

        return BuildErrorResult<TResponse>(responseContent, errorCode, response.StatusCode);
    }
    
    
    private async Task<Response<string>> ExecuteDirectRequestAsync(string url, HttpMethod httpMethod,
        HttpContent? content = null, Dictionary<string, string>? headers = null)
    {
        var response = await ExecuteRequest(url, httpMethod, content, headers);

        if (response.IsSuccessStatusCode)
        {
            var deserializedResponse = await response.Content.ReadAsStringAsync();
            return new Response<string>(deserializedResponse);
        }

        var responseContent = await response.Content.ReadAsStringAsync();

        var errorCode = (int)response.StatusCode;

        return BuildErrorResult<string>(responseContent, errorCode, response.StatusCode);
    }

    private Response<TResponse> BuildErrorResult<TResponse>(string responseContent, int errorCode,
        HttpStatusCode httpStatusCode)
        where TResponse : class
    {
        return new Response<TResponse>(success: false, errors: new List<string>(new[] { string.IsNullOrEmpty(responseContent) ? ErrorMessage.ExternalServiceError : responseContent }));
    }
}