using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataValues.Update;

public class UpdateMetadataValueRequest : IRequest
{
    public Guid MetadataValueId { get; set; }
    public string Value { get; set; }
    public int Order { get; set; }
}

