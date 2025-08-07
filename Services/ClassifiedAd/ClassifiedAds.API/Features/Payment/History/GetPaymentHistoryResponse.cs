namespace ClassifiedAds.API.Features.Payment.History;

public class GetPaymentHistoryResponse
{
    public string Customer { get; set; }
    public Guid PaymentId { get; set; }
    public DateTime InvoiceDate { get; set; }
    public string Status { get; set; }
    public string Amount { get; set; }
    public string Currency { get; set; }
    public string? InvoiceFileUrl { get; set; }
}