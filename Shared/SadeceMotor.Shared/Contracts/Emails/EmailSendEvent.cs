namespace SadeceMotor.Shared.Contracts.Emails;

public record EmailSendEvent(
    string Email,
    string Title,
    string? Body = null);