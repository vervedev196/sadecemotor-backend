using MediatR;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SadeceMotor.Shared.Models;
using Social.Data.Relational.Enums;

namespace Social.API.Features.Communities.Create;

public class CreateCommunityRequest : IRequest<Response<CreateCommunityResponse>>
{
    public string? Name { get; set; }
    public string? LogoUrl { get; set; }
    public string? CoverUrl { get; set; }
    public string? Description { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public CommunityPrivacyType Type { get; set; }

    [JsonIgnore] public Guid AccountId { get; set; }
    [JsonIgnore] public string? CreatedBy { get; set; }
}