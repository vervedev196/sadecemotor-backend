namespace SadeceMotor.Shared.Contracts.Logging;

public record LogMessageEvent(
    string ConnectionId,
    string RequestId,
    string RequestUrl,
    string RequestMethod,
    string QueryParams,
    string ClientIp,
    DateTime? RequestTime = null,
    int? ResponseStatus = null,
    string? UserAgent = null,
    string? AccountId = null,
    bool IsAuthenticated = false,
    string? RequestBody = null,
    string? ResponseBody = null,
    DateTime? ResponseTime = null
);