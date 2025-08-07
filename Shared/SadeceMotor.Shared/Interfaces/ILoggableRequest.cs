using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using SadeceMotor.Shared.Models;

namespace SadeceMotor.Shared.Interfaces;

public interface ILoggableRequest
{
    [BindNever] [JsonIgnore]
    LoggableRequestModel Loggable { get; }
}

public abstract class LoggableRequest : ILoggableRequest
{
    [BindNever] [JsonIgnore]
    public virtual LoggableRequestModel Loggable { get; } = new();
}