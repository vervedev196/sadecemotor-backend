using Social.Data.Relational.Enums;

namespace Social.API.Features.Friendships.GetMyFriends;

public class GetMyFriendsResponse(Guid accountId, string fullName, string profilePicture, string userName, FriendshipStatus status)
{
    public Guid AccountId { get; set; } = accountId;
    public string FullName { get; set; } = fullName;
    public string ProfilePicture { get; set; } = profilePicture;
    public string UserName { get; set; } = userName;
    public FriendshipStatus Status { get; set; } = status;
}