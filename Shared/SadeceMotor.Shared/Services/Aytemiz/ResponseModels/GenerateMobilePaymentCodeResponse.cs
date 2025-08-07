using Newtonsoft.Json;

namespace SadeceMotor.Shared.Services.Aytemiz.ResponseModels;

public class GenerateMobilePaymentCodeResponse : AytemizServiceResponse
{
    public int? PaymentCode { get; set; }
    public DateTime? ExpireDate { get; set; }
}