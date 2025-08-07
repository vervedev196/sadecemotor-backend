using Social.Data.Relational.Enums;

namespace Social.API.Features.Communities.GetCommunitiesByAccountId;

public class GetCommunitiesByAccountIdResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string LogoUrl { get; set; }
    public string CoverUrl { get; set; }
    public int MembersCount { get; set; }
    public bool Joined { get; set; }
    public CommunityPrivacyType PrivacyType { get; set; }
}