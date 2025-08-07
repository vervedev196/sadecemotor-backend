using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataTypeGroups.Create;

public class CreateMetadataTypeGroupRequest : IRequest<Response<CreateMetadataTypeGroupResponse>>
{
    public string Name { get; set; }
    public string CreatedBy { get; set; }
}