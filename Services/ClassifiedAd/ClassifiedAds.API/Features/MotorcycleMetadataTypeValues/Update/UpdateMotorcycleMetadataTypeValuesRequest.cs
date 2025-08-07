using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.API.Features.MotorcycleMetadataTypeValues.Update;

public class UpdateMotorcycleMetadataTypeValuesRequest : LoggableRequest, IRequest
{
    [JsonIgnore] public Guid MotorcycleMetadataTypeValueId { get; set; }
    public Guid? MetadataValueId { get; set; }
    [JsonIgnore] public string ModifiedBy { get; set; }
}