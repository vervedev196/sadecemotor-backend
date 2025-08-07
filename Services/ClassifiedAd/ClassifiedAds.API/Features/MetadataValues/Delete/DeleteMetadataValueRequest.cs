using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataValues.Delete;

public class DeleteMetadataValueRequest(Guid metadataValueId, string deletedBy) : IRequest
{
    public Guid MetadataValueId { get; } = metadataValueId;
    public string DeletedBy { get; } = deletedBy;
}

