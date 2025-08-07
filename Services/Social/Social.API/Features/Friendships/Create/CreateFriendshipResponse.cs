using Social.Data.Relational.Enums;

namespace Social.API.Features.Friendships.Create;

public class CreateFriendshipResponse
{
    public Guid Id { get; set; }
    public Guid FromAccountId { get; set; }
    public string FromFullName { get; set; }
    public string FromProfilePicture { get; set; }
    public string FromUserName { get; set; }
    public Guid ToAccountId { get; set; }
    public string ToFullName { get; set; }
    public string ToProfilePicture { get; set; }
    public string ToUserName { get; set; }
    public FriendshipStatus Status { get; set; }
}