using Social.Data.Relational.Enums;

namespace Social.API.Features.Events.MemberSearch;

public class EventMemberSearchResponse
{
    public Guid Id { get; set; }
    public string FullName { get; set; }
    public string? Username { get; set; }
    public string? ProfilePicture { get; set; }
    public bool IsMyFriend { get; set; }
    public FriendshipStatus FriendshipStatus { get; set; }
}