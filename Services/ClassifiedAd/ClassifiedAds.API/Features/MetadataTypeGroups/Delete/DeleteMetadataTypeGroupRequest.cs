using MediatR;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataTypeGroups.Delete;

public class DeleteMetadataTypeGroupRequest(Guid metadataTypeGroupId) : LoggableRequest, IRequest
{
    public Guid MetadataTypeGroupId { get; } = metadataTypeGroupId;
}

