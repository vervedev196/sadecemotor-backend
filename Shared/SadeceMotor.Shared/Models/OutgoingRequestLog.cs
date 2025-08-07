using SadeceMotor.Shared.Interfaces;

namespace SadeceMotor.Shared.Models;

public class OutgoingRequestLog : IEntity
{
    public Guid OutgoingRequestLogId { get; protected set; }
    public DateTime Date { get; set; }
    public string HandlerName { get; protected set; }
    public string? Uri { get; set; }
    public string Method { get; set; }
    public string? RequestBody { get; set; }
    public int? ResponseCode { get; set; }
    public int? Duration { get; set; }
    public string? ResponseBody { get; set; }
    public string? ErrorMessage { get; set; }
    public string? ResponseHeaders { get; set; }
    public string? Username { get; set; }

    public OutgoingRequestLog(string handlerName, string uri, string method)
    {
        OutgoingRequestLogId = Guid.NewGuid();
        Date = DateTime.UtcNow;
        
        HandlerName = handlerName;
        Uri = uri;
        Method = method;
    }

    public void SetRequest(string requestBody)
    {
        RequestBody = requestBody;
    }

    public void SetResponse(int duration, int? responseCode, string responseBody, string errorMessages,
        string responseHeaders)
    {
        Duration = duration;
        ResponseCode = responseCode;
        ResponseBody = responseBody;
        ErrorMessage = errorMessages;
        ResponseHeaders = responseHeaders;
    }
}