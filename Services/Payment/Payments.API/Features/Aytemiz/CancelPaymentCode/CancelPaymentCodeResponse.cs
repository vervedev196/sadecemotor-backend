using SadeceMotor.Shared.Services.Aytemiz.ResponseModels;

namespace Payments.API.Features.Aytemiz.CancelPaymentCode;

public class CancelPaymentCodeResponse
{
    public CancelPaymentCodeResponse(string paymentCode, AytemizPaymentCodeStatus paymentCodeStatus)
    {
        PaymentCode = paymentCode;
        PaymentCodeStatus = paymentCodeStatus;
    }

    public string PaymentCode { get; set; }
    public AytemizPaymentCodeStatus PaymentCodeStatus { get; set; }
}