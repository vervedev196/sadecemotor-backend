namespace SadeceMotor.Shared.Contracts.Identity.Accounts;

public record AccountDeletedEvent(Guid AccountId, string DeletedBy);