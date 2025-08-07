namespace SadeceMotor.Shared.Contracts.LoginCodes;

public record LoginCodeRequested(string PhoneNumber, string FirstName, string Code);