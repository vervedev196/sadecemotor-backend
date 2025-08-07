namespace SadeceMotor.Shared.Services.Aytemiz.RequestModels;

public class CancelPaymentCardByTokenRequest : AytemizAuthConfig
{
    public string PaymentCardToken { get; set; }
}