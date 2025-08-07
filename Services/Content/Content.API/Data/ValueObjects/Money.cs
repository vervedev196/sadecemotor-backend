namespace Content.API.Data.ValueObjects;

public record Money(decimal Amount, string Currency = "TL");