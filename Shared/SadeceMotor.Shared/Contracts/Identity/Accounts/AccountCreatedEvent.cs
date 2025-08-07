namespace SadeceMotor.Shared.Contracts.Identity.Accounts;

public record AccountCreatedEvent(Guid AccountId, string Email, string FirstName, string LastName, string PhoneNumber);