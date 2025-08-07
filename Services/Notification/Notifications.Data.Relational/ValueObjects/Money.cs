namespace Notifications.Data.Relational.ValueObjects;

public record Money(decimal Amount, string Currency = "TL");