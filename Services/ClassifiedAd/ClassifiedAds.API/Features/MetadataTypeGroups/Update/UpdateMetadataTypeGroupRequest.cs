using MediatR;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataTypeGroups.Update;

public class UpdateMetadataTypeGroupRequest : LoggableRequest, IRequest
{
    internal Guid MetadataTypeGroupId { get; set; }
    public string Name { get; set; }
}