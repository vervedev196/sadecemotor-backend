namespace SadeceMotor.Shared.Contracts.Social.Events;

public record LeftFromEvent(Guid EventId, Guid AccountId, string EventName);