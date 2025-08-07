namespace SadeceMotor.Shared.Contracts.Social.Posts;

public record PostLiked(Guid PostId, Guid AccountId, string LikedAccountFullName, string LikedAccountImageUrl);