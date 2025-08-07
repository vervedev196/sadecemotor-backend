namespace Payments.API.Features.Payments.Confirm;

public class ConfirmPaymentResponse
{
    public bool Success { get; set; }
    public string ErrorMessage { get; set; }
    public string RedirectUrl { get; set; }
}