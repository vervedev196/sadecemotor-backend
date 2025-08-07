using Social.Data.Relational.Enums;

namespace Social.API.Features.Events.GetAllMembers;

public class GetAllEventMembersResponse
{
    public Guid AccountId { get; set; }
    public string AccountFullName { get; set; }
    public string? UserName { get; set; }
    public string? ProfilePictureUrl { get; set; }
    public bool IsMyFriend { get; set; }
    public FriendshipStatus FriendshipStatus { get; set; }
}