using Newtonsoft.Json;

namespace SadeceMotor.Shared.Services.Aytemiz.RequestModels;

public class CancelMobilePaymentCodeRequest : AytemizAuthConfig
{
    public string PaymentCode { get; set; }
    [JsonProperty("CustomerID")]
    public int CustomerId { get; set; }
}