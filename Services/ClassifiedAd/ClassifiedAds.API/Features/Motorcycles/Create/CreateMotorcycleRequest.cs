using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Motorcycles.Create;

public class CreateMotorcycleRequest : IRequest<Response<CreateMotorcycleResponse>>
{
    public string Name { get; set; }
    public Guid BrandId { get; set; }
    public Guid BrandModelId { get; set; }
    internal string CreatedBy { get; set; }
}