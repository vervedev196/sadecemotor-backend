using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.API.Features.ClassifiedAds.StatusChange;

public class ClassifiedAdStatusChangeRequest : LoggableRequest, IRequest
{
    [JsonIgnore] public Guid ClassifiedAdId { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public ClassifiedAdStatusType Status { get; set; }

    public string Reason { get; set; }
    [JsonIgnore] public string ModifiedBy { get; set; }
}