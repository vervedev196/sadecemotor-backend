using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.API.Features.ClassifiedAds.MarkAsPassive;

public class MarkAsPassiveRequest(string reason, string modifiedBy) : LoggableRequest, IRequest
{
    [JsonIgnore] public int ClassifiedAdNumber { get; set; }
    public string Reason { get; } = reason;
    [JsonIgnore] public string ModifiedBy { get; set; }
}