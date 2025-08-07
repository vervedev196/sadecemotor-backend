using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataTypes.GetById;

public class GetMetadataTypeByIdRequest(Guid metadataTypeId) : IRequest<Response<GetMetadataTypeByIdResponse>>
{
    public Guid MetadataTypeId { get; } = metadataTypeId;
}