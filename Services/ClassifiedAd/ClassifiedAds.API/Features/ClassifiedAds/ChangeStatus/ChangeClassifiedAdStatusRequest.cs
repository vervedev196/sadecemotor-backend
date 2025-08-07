using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.API.Features.ClassifiedAds.ChangeStatus;

public class ChangeClassifiedAdStatusRequest :LoggableRequest, IRequest
{
    [JsonIgnore] public Guid Id { get; set; }
    [JsonConverter(typeof(StringEnumConverter))]
    public ClassifiedAdStatusType Status { get; set; }
    [JsonIgnore]
    public Guid AccountId { get; set; }
    public string Reason { get; set; }
    [JsonIgnore] public string ModifiedBy { get; set; }
}