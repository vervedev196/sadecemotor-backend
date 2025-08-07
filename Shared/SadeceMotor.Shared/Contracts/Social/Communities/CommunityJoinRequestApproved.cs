namespace SadeceMotor.Shared.Contracts.Social.Communities;

public record CommunityJoinRequestApproved(Guid CommunityId, string CommunityName, Guid AccountId, string CommunityLogoUrl);