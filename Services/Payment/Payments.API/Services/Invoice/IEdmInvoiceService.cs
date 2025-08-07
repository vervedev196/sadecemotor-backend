namespace Payments.Consumer.Services.Invoice;

public interface IEdmInvoiceService
{
    Task<(string? alias, bool result)> CheckUserAsync(string taxNumber);
    Task<byte[]> GetInvoice(string UUID);
    Task<(bool Status, string Uuid, string XmlBody, string ErrorMessage)> SendInvoiceAsync(SendInvoiceModel model);
    Task<int> GetUserCreditCount();
}