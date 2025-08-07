namespace SadeceMotor.Shared.Contracts.Social.Posts;

public record PostShared(Guid PostId, Guid AccountId, string SharedAccountImageUrl);