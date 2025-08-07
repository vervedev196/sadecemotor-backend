using Social.Data.Relational.Enums;
using Social.Data.Relational.ValueObjects;

namespace Social.API.Features.Communities.GetById;

public class GetCommunityByIdResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string LogoUrl { get; set; }
    public string? CroppedLogoUrl { get; set; }
    public string? CroppedCoverImageUrl { get; set; }
    public string? CoverImageUrl { get; set; }
    public ImagePosition? ImagePosition { get; set; }
    public CommunityPrivacyType PrivacyType { get; set; }
    public int MembersCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsModerator { get; set; }
    public bool Requested { get; set; }
    public bool Joined { get; set; }
}