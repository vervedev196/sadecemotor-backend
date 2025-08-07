using Microsoft.AspNetCore.Mvc.ModelBinding;
using Newtonsoft.Json;

namespace SadeceMotor.Shared.Models;

public class LoggableRequestModel(bool logRequest = true, bool logResponse = true, bool ignoreRequestBody = false)
{
    [BindNever] [JsonIgnore] public bool LogRequest { get; } = logRequest;
    [BindNever] [JsonIgnore] public bool LogResponse { get; } = logResponse;
    [BindNever] [JsonIgnore] public bool IgnoreRequestBody { get; } = ignoreRequestBody;
}