using Newtonsoft.Json;

namespace Payments.API.Features.HangiKredi.ProductList;

public class CreditProductListResponse
{
    public string Status { get; set; }
    public List<CreditProductResponse> Data { get; set; }
    public string Search_list_url { get; set; }
    public List<object> Nativecards { get; set; }
    public string Message { get; set; }
}

public class CreditProductResponse
{
    public string BankCode { get; set; }
    public int BankId { get; set; }
    public string ProductSeoUrl { get; set; }
    public string BankSeoUrl { get; set; }
    public int CreditType { get; set; }
    public bool IsKatilim { get; set; }
    public double Expense { get; set; }
    public int Application { get; set; }
    public bool IsActiveRecourse { get; set; }
    public object AppraisementFee { get; set; }
    public object MortgageFee { get; set; }
    public int Id { get; set; }
    public string Bank { get; set; }
    public string Name { get; set; }
    [JsonProperty("bank_logo")]
    public string BankLogo { get; set; }
    [JsonProperty("bank_logo_png")]
    public string BankLogoPng { get; set; }
    [JsonProperty("total_amount")]
    public double TotalAmount { get; set; }
    [JsonProperty("monthly_amount")]
    public double MonthlyAmount { get; set; }
    public double Interest { get; set; }
    [JsonProperty("cost_rate")]
    public double CostRate { get; set; }
    [JsonProperty("cost_comission")]
    public double CostComission { get; set; }
    public double Cost { get; set; }
    public string BankRedirectLink { get; set; }
    public string Link { get; set; }
    public RedirectProduct RedirectProduct { get; set; }
}

public class RedirectProduct
{
    public int BankId { get; set; }
    public object RedirectText { get; set; }
    public object RedirectButtonText { get; set; }
    public object RedirectUrl { get; set; }
    public object BankLogo { get; set; }
    public object BankLogoPng { get; set; }
    public object BankName { get; set; }
}
