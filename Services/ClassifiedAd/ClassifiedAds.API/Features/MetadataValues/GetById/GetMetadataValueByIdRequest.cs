using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataValues.GetById;

public class GetMetadataValueByIdRequest(Guid metadataValueId) : IRequest<Response<GetMetadataValueByIdResponse>>
{
    public Guid MetadataValueId { get; } = metadataValueId;
}