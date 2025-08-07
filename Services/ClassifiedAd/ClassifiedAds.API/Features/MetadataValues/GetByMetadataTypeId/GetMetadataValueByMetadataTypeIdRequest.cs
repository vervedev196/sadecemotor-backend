using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataValues.GetByMetadataTypeId;

public class GetMetadataValueByMetadataTypeIdRequest(Guid metadataTypeId) : IRequest<Response<List<GetMetadataValueByMetadataTypeIdResponse>>>
{
    public Guid MetadataTypeId { get; } = metadataTypeId;
}