using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.API.Features.Motorcycles.Update;

public class UpdateMotorcycleRequest : LoggableRequest, IRequest
{
    [JsonIgnore] public Guid MotorcycleId { get; set; }
    public Guid BrandId { get; set; }
    public Guid BrandModelId { get; set; }
    public string Name { get; set; }
    [JsonIgnore] public string ModifiedBy { get; set; }
}