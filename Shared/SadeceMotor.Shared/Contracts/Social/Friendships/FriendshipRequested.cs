namespace SadeceMotor.Shared.Contracts.Social.Friendships;

public record FriendshipRequested(Guid FromAccountId, string FromFullName, Guid ToAccountId, string ToFullName, string FromProfileImageUrl);