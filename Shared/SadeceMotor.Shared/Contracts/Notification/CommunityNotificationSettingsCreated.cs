namespace SadeceMotor.Shared.Contracts.Notification;

public record CommunityNotificationSettingsCreated(Guid AccountId, Guid CommunityId);

public record CommunityNotificationSettingsDeleted(Guid AccountId, Guid CommunityId);