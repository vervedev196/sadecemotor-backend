using Social.Data.Relational.Enums;

namespace Social.API.Features.Communities.GetAllMembers;

public class GetAllCommunityMembersResponse
{
    public Guid AccountId { get; set; }
    public string FullName { get; set; }
    public string ProfilePhoto { get; set; }
    public string UserName { get; set; }
    public bool IsMyFriend { get; set; }
    public FriendshipStatus FriendshipStatus { get; set; }
    public bool IsOwner { get; set; }
}