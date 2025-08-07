namespace SadeceMotor.Shared.Contracts.Social.Communities;

public record CommunityJoined(Guid CommunityId, string CommunityName, Guid AccountId, string CommunityLogoUrl);