namespace SadeceMotor.Shared.Contracts.Social.Events;

public record JoinedEvent(Guid EventId, Guid AccountId, string EventName, string EventCoverUrl, DateTime? EventDate, string? EventLocation);