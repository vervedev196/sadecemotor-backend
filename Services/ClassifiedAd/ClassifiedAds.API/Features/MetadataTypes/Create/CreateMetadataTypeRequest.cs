using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataTypes.Create;

public class CreateMetadataTypeRequest : IRequest<Response<CreateMetadataTypeResponse>>
{
    public Guid CategoryId { get; set; }
    public string Name { get; set; }
    public string? Suffix { get; set; }
}