using Newtonsoft.Json;

namespace SadeceMotor.Shared.Services.Aytemiz.ResponseModels;

public class ListMobilePaymentCodesResponse : AytemizServiceResponse
{
    public List<PaymentCodeList> PaymentCodeList { get; set; }
}

public class PaymentCodeList
{
    public int PaymentCode { get; set; }
    public int PaymentCodeStatus { get; set; }
    public double MoneyAmount { get; set; }
    public double UsedMoneyAmount { get; set; }
    public DateTime ExpireDate { get; set; }
    public string PlateNumber { get; set; }
    public string StationInfo { get; set; }
    public double LiterAmount { get; set; }
    public string ProductCode { get; set; }
    public DateTime InsertionTime { get; set; }
    [JsonProperty("PartnerTxID")]
    public object PartnerTxId { get; set; }
    [JsonProperty("CodeID")]
    public object CodeId { get; set; }
}