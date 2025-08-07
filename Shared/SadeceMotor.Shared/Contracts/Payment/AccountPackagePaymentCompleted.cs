namespace SadeceMotor.Shared.Contracts.Payment;

public record AccountPackagePaymentCompleted(Guid AccountPackageId, Guid AccountId, Guid PaymentId, bool Status, string Message);