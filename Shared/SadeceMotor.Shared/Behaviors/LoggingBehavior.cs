using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using SadeceMotor.Shared.Contracts.Logging;
using SadeceMotor.Shared.Interfaces;

namespace SadeceMotor.Shared.Behaviors;

public class LoggingBehavior<TRequest, TResponse>(
    ILogger<LoggingBehavior<TRequest, TResponse>> logger,
    IHttpContextAccessor contextAccessor,
    IBus bus) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Handling {Name}", typeof(TRequest).Name);
        var requestId = Guid.NewGuid().ToString();
        if (request is not ILoggableRequest loggableRequest)
        {
            return await next();
        }
        
        var requestTime = DateTime.UtcNow;
        //Request Header alalım.
        if (loggableRequest.Loggable.LogRequest)
        {
            await bus.Publish(new LogMessageEvent(
                ConnectionId: contextAccessor.HttpContext.Request.HttpContext.Connection.Id,
                RequestId: requestId,
                RequestUrl: contextAccessor.HttpContext.Request.Path,
                RequestMethod: contextAccessor.HttpContext.Request.Method,
                QueryParams: contextAccessor.HttpContext.Request.QueryString.Value ?? "",
                RequestTime: requestTime,
                ClientIp: GetRequestIP(),
                UserAgent: contextAccessor.HttpContext.Request.Headers["User-Agent"].ToString(),
                RequestBody: loggableRequest.Loggable.IgnoreRequestBody ? null : JsonConvert.SerializeObject(loggableRequest),
                IsAuthenticated: contextAccessor.HttpContext.User.Identity?.IsAuthenticated ?? false,
                AccountId: contextAccessor.HttpContext.User.Identity?.Name), cancellationToken);
        }

        var response = await next();

        if (loggableRequest.Loggable.LogResponse)
        {
            await bus.Publish(new LogMessageEvent(
                ConnectionId: contextAccessor.HttpContext.Request.HttpContext.Connection.Id,
                RequestId: requestId,
                RequestUrl: contextAccessor.HttpContext.Request.Path,
                RequestMethod: contextAccessor.HttpContext.Request.Method,
                RequestTime: requestTime,
                QueryParams: contextAccessor.HttpContext.Request.QueryString.Value ?? "",
                ClientIp: GetRequestIP(),
                UserAgent: contextAccessor.HttpContext.Request.Headers["User-Agent"].ToString(),
                RequestBody: loggableRequest.Loggable.IgnoreRequestBody ? null : JsonConvert.SerializeObject(loggableRequest),
                IsAuthenticated: contextAccessor.HttpContext.User.Identity?.IsAuthenticated ?? false,
                AccountId: contextAccessor.HttpContext.User.Identity?.Name,
                ResponseTime: DateTime.UtcNow,
                ResponseBody: JsonConvert.SerializeObject(response),
                ResponseStatus: contextAccessor.HttpContext.Response.StatusCode), cancellationToken);
        }

        logger.LogInformation("Handled {Name}", typeof(TResponse).Name);
        return response;
    }

    public string GetRequestIP(bool tryUseXForwardHeader = true)
    {
        string ip = null;

        // todo support new "Forwarded" header (2014) https://en.wikipedia.org/wiki/X-Forwarded-For

        // X-Forwarded-For (csv list):  Using the First entry in the list seems to work
        // for 99% of cases however it has been suggested that a better (although tedious)
        // approach might be to read each IP from right to left and use the first public IP.
        // http://stackoverflow.com/a/43554000/538763
        //
        if (tryUseXForwardHeader)
            ip = SplitCsv(GetHeaderValueAs<string>("X-Forwarded-For")).FirstOrDefault();

        // RemoteIpAddress is always null in DNX RC1 Update1 (bug).
        if (IsNullOrWhitespace(ip) && contextAccessor.HttpContext?.Connection?.RemoteIpAddress != null)
            ip = contextAccessor.HttpContext.Connection.RemoteIpAddress.ToString();

        if (IsNullOrWhitespace(ip))
            ip = GetHeaderValueAs<string>("REMOTE_ADDR");

        // _httpContextAccessor.HttpContext?.Request?.Host this is the local host.

        //if (IsNullOrWhitespace(ip))
        //    throw new Exception("Unable to determine caller's IP.");

        return ip;
    }

    public T GetHeaderValueAs<T>(string headerName)
    {
        StringValues values;

        if (contextAccessor.HttpContext?.Request?.Headers?.TryGetValue(headerName, out values) ?? false)
        {
            string rawValues = values.ToString(); // writes out as Csv when there are multiple.

            if (!IsNullOrWhitespace(rawValues))
                return (T)Convert.ChangeType(values.ToString(), typeof(T));
        }

        return default(T);
    }

    public static List<string> SplitCsv(string csvList, bool nullOrWhitespaceInputReturnsNull = false)
    {
        if (string.IsNullOrWhiteSpace(csvList))
            return nullOrWhitespaceInputReturnsNull ? null : new List<string>();

        return csvList
            .TrimEnd(',')
            .Split(',')
            .AsEnumerable<string>()
            .Select(s => s.Trim())
            .ToList();
    }

    public static bool IsNullOrWhitespace(string s)
    {
        return String.IsNullOrWhiteSpace(s);
    }
}