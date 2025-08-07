using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Social.Data.Relational.Enums;

namespace Social.API.Features.Communities.Create;

public class CreateCommunityResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
    public string Description { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public CommunityPrivacyType Type { get; set; }
}