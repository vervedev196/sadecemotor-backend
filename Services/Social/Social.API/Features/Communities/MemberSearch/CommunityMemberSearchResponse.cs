using Social.Data.Relational.Enums;

namespace Social.API.Features.Communities.MemberSearch;

public class CommunityMemberSearchResponse
{
    public Guid Id { get; set; }
    public string AccountFullName { get; set; }
    public string? UserName { get; set; }
    public string? ProfilePictureUrl { get; set; }
    public bool IsMyFriend { get; set; }
    public FriendshipStatus FriendshipStatus { get; set; }
    public bool IsOwner { get; set; }
}