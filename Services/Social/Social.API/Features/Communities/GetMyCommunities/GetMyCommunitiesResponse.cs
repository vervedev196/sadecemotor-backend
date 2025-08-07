using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Social.Data.Relational.Enums;

namespace Social.API.Features.Communities.GetMyCommunities;

public class GetMyCommunitiesResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? LogoUrl { get; set; }
    public string? CoverUrl { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public CommunityPrivacyType PrivacyType { get; set; }

    public int MembersCount { get; set; }
    public List<string?> Avatars { get; set; }
    public bool Joined { get; set; }
    public bool IsOwner { get; set; }
}