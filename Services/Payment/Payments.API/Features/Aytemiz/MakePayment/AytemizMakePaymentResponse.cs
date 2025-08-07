namespace Payments.API.Features.Aytemiz.MakePayment;

public class AytemizMakePaymentResponse
{
    public bool Success { get; set; }
    public string ErrorMessage { get; set; }
    public string RedirectUrl { get; set; }
}