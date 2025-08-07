using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MotorcycleMetadataTypeValues.GetById;

public class GetMotorcycleMetadataTypeValuesByIdRequest(Guid id)
    : IRequest<Response<GetMotorcycleMetadataTypeValuesByIdResponse>>
{
    public Guid Id { get; set; } = id;
}