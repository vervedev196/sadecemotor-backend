using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Communities.GetAllWithSearch;

public class GetAllCommunitiesWithSearchResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string LogoUrl { get; set; }
    public string CoverUrl { get; set; }
    public int MembersCount { get; set; }
    public bool Joined { get; set; }
    public ElasticCommunityPrivacyType PrivacyType { get; set; }
    public List<string>? Avatars { get; set; }
}