namespace SadeceMotor.Shared.Contracts.Social.Posts;

public record PostCommented(Guid PostId, Guid AccountId, string FullName, string CommentAccountImageUrl);