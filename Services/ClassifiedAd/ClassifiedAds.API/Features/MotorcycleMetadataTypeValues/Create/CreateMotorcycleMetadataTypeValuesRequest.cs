using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MotorcycleMetadataTypeValues.Create;

public class CreateMotorcycleMetadataTypeValuesRequest : LoggableRequest, IRequest
{
    [JsonIgnore] public Guid MotorcycleId { get; set; }
    public List<MotorcycleMetadataValues> Values { get; set; }
    [JsonIgnore] public string CreatedBy { get; set; }
}

public class MotorcycleMetadataValues
{
    public Guid MetadataTypeId { get; set; }
    public Guid MetadataValueId { get; set; }
}