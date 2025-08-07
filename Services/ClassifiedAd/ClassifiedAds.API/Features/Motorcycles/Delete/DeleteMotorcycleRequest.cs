using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.API.Features.Motorcycles.Delete;

public class DeleteMotorcycleRequest(Guid brandId, string deletedBy) : LoggableRequest, IRequest
{
    public Guid Id { get; } = brandId;
    [JsonIgnore] public string DeletedBy { get; } = deletedBy;
}