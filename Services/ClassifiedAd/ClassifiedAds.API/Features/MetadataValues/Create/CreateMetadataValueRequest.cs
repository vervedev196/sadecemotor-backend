using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataValues.Create;

public class CreateMetadataValueRequest : IRequest<Response<CreateMetadataValueResponse>>
{
    public Guid MetadataTypeId { get; set; }
    public string Value { get; set; }
    public int Order { get; set; }
}

