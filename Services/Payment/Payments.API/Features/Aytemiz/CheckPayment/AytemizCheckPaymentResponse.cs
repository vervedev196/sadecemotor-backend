namespace Payments.API.Features.Aytemiz.CheckPayment;

public class AytemizCheckPaymentResponse
{
    public string PlateNumber { get; set; }
    public string? MobilePaymentCode { get; set; }
    public DateTime? ExpireDate { get; set; }
    public decimal? Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
}