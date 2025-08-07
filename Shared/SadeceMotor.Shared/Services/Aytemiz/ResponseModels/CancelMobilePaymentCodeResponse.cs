namespace SadeceMotor.Shared.Services.Aytemiz.ResponseModels;

public class CancelMobilePaymentCodeResponse : AytemizServiceResponse
{
    public string PaymentCode { get; set; }
    public int PaymentCodeStatus { get; set; }
}