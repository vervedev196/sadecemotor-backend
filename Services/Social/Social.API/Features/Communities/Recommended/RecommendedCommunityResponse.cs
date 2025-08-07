using Social.Data.Relational.Enums;

namespace Social.API.Features.Communities.Recommended;

public class RecommendedCommunityResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string LogoUrl { get; set; }
    public string CoverUrl { get; set; }
    public int MembersCount { get; set; }
    public List<string>? Avatars { get; set; }
    public CommunityPrivacyType PrivacyType { get; set; }
}