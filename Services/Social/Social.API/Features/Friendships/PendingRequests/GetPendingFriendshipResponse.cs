using Social.Data.Relational.Enums;

namespace Social.API.Features.Friendships.PendingRequests;

public class GetPendingFriendshipResponse
{
    public Guid Id { get; set; }
    public string FullName { get; set; }
    public string ProfilePicture { get; set; }
    public string UserName { get; set; }
    public FriendshipStatus Status { get; set; }
}