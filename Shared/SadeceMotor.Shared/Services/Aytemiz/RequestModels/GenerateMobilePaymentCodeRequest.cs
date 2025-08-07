using Newtonsoft.Json;

namespace SadeceMotor.Shared.Services.Aytemiz.RequestModels;

public class GenerateMobilePaymentCodeRequest : AytemizAuthConfig
{
    [JsonProperty("MobilePhone")]
    public string MobilePhone { get; set; }

    [JsonProperty("MoneyAmount")]
    public double MoneyAmount { get; set; }

    [JsonProperty("PlateNumber")]
    public string PlateNumber { get; set; }

    [JsonProperty("CustomerID")]
    public int CustomerId { get; set; }

    [JsonProperty("PartnerTxID")]
    public int PartnerTxId { get; set; }

    [JsonProperty("PreauthRequest")]
    public string PreAuthRequest { get; set; }

    [JsonProperty("PreauthResponse")]
    public string PreAuthResponse { get; set; }
}