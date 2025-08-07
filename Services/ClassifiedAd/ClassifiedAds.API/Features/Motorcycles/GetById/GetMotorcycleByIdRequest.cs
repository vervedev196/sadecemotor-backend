using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Motorcycles.GetById;

public class GetMotorcycleByIdRequest(Guid motorcycleId) : IRequest<Response<GetMotorcycleByIdResponse>>
{
    public Guid MotorcycleId { get; } = motorcycleId;
}