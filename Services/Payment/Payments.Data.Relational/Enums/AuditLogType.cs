namespace Payments.Data.Relational.Enums;

public enum AuditLogType
{
    CreatePayment,
    PaymentTransactionResult,
    ConfirmPayment,
    CheckPayment,
    SendInvoice
}