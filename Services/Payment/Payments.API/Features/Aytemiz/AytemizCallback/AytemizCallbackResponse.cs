namespace Payments.API.Features.Aytemiz.AytemizCallback;

public class AytemizCallbackResponse
{
    public bool Success { get; set; }
    public string ErrorMessage { get; set; }
    public string RedirectUrl { get; set; }
}