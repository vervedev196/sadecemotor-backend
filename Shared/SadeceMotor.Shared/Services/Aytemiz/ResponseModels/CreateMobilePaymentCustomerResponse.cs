using Newtonsoft.Json;

namespace SadeceMotor.Shared.Services.Aytemiz.ResponseModels;

public class CreateMobilePaymentCustomerResponse : AytemizServiceResponse
{
    public string Plate { get; set; }
    public DateTime RegistrationDate { get; set; }
    [JsonProperty("CustomerID")]
    public string CustomerId { get; set; }
    public string CardNumber { get; set; }
}