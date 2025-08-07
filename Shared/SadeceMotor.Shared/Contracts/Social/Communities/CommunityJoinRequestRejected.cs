namespace SadeceMotor.Shared.Contracts.Social.Communities;

public record CommunityJoinRequestRejected(Guid CommunityId, string CommunityName, Guid AccountId, string CommunityLogoUrl);