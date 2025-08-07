using System.Net;
using System.Text;
using Newtonsoft.Json;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Models;

namespace SadeceMotor.Shared.Services;

public interface IContentApiServiceClient
{
    Task<(HttpStatusCode HttpStatus, Response<CourseAccountForPaymentResponse>? Response)> CreateCourseAccountAsync(Guid accountId, Guid courseId);
    Task<(HttpStatusCode HttpStatus, Response<object>? Response)> ActivateCourseAccountAsync(Guid accountId, Guid courseId, Guid paymentId);
}

public class ContentApiServiceClient(IHttpClientFactory httpClientFactory) : IContentApiServiceClient
{
    private readonly HttpClient _httpClient = httpClientFactory.CreateClient("ContentApiClient");
    private readonly string _createAccountCourseEndpoint = $"{ApiConfigurationConstants.ContentUrl}/course-account/start-payment";
    private readonly string _activateAccountCourseEndpoint = $"{ApiConfigurationConstants.ContentUrl}/course-account/activate-payment";

    public async Task<(HttpStatusCode HttpStatus, Response<CourseAccountForPaymentResponse>? Response)> CreateCourseAccountAsync(Guid accountId, Guid courseId)
    {
        var payload = new
        {
            CourseId = courseId,
            AccountId = accountId
        };

        var json = JsonConvert.SerializeObject(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var httpClientResponse = await _httpClient.PostAsync(_createAccountCourseEndpoint, content);

        var responseString = await httpClientResponse.Content.ReadAsStringAsync();
        var response = JsonConvert.DeserializeObject<Response<CourseAccountForPaymentResponse>>(responseString);
        return (httpClientResponse.StatusCode, response);
    }
    
    public async Task<(HttpStatusCode HttpStatus,  Response<object>? Response)> ActivateCourseAccountAsync(Guid accountId, Guid courseId, Guid paymentId)
    {
        var payload = new
        {
            CourseId = courseId,
            AccountId = accountId,
            PaymentId = paymentId
        };

        var json = JsonConvert.SerializeObject(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var httpClientResponse = await _httpClient.PostAsync(_activateAccountCourseEndpoint, content);

        var responseString = await httpClientResponse.Content.ReadAsStringAsync();
        var response = JsonConvert.DeserializeObject<Response<object>>(responseString);
        
        return (httpClientResponse.StatusCode, response);
    }
}

public class CourseAccountForPaymentResponse
{
    public Guid AccountId { get; set; }
    public Guid CourseId { get; set; }
    public string CourseName { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; }
}