using MediatR;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Social.Data.Relational.Enums;

namespace Social.API.Features.Communities.Update;

public class UpdateCommunityRequest : IRequest
{
    [JsonIgnore] public Guid CommunityId { get; set; }   
    public string? Name { get; set; }
    public string? LogoUrl { get; set; }
    public string? CoverUrl { get; set; }
    public string? Description { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public CommunityPrivacyType Type { get; set; }

    [JsonIgnore] public Guid AccountId { get; set; }
    [JsonIgnore] public string? ModifiedBy { get; set; }
    [JsonIgnore] public string? Role { get; set; }
}