using Social.Data.Relational.Enums;

namespace Social.API.Features.Posts.GetPostLikes;

public class GetPostLikesResponse
{
    public Guid AccountId { get; set; }
    public string AccountFullName { get; set; }
    public string? UserName { get; set; }
    public string? ProfilePictureUrl { get; set; }
    public DateTime? LikeDate { get; set; }
    public bool IsMyFriend { get; set; }
    public FriendshipStatus FriendshipStatus { get; set; }
}