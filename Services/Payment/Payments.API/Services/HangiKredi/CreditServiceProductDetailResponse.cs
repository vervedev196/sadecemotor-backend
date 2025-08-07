using Newtonsoft.Json;

namespace Payments.API.Services.HangiKredi;

public class CreditServiceProductDetailResponse
{
    public string Status { get; set; }
    public CreditServiceProductDetail Product { get; set; }
    public string Message { get; set; }
    
}

public class CreditServiceProductDetail
{
    public string Remarks { get; set; }
    public string Insurance { get; set; }
    [JsonProperty("requested_documents")]
    public string RequestedDocuments { get; set; }
    [JsonProperty("total_interest")]
    public double TotalInterest { get; set; }
    [JsonProperty("payment_plans")]
    public List<CreditServiceProductPaymentPlan> PaymentPlans { get; set; }
    public object Guarantee { get; set; }
    public object Comission { get; set; }
    public object GuarantorCount { get; set; }
    public int Application { get; set; }
    public bool IsActiveRecourse { get; set; }
    [JsonProperty("crediting_rate_desc")]
    public object CreditingRateDesc { get; set; }
    public object AppraisementFee { get; set; }
    public object MortgageFee { get; set; }
    public object Expense { get; set; }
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
    [JsonProperty("bankRedirectLink")]
    public string BankRedirectLink { get; set; }
    public string Link { get; set; }
    public CreditServiceRedirectProduct RedirectProduct { get; set; }
}

public class CreditServiceProductPaymentPlan
{
    public string Month { get; set; }
    [JsonProperty("montly_amount")]
    public string MontlyAmount { get; set; }
    public string Amount { get; set; }
    [JsonProperty("interest_rate")]
    public string InterestRate { get; set; }
    public string Kkdf { get; set; }
    public string Bsmv { get; set; }
    public string Balance { get; set; }
    [JsonProperty("interest_amount")]
    public string InterestAmount { get; set; }
}

public class CreditServiceRedirectProduct
{
    public int BankId { get; set; }
    public object RedirectText { get; set; }
    public object RedirectButtonText { get; set; }
    public object RedirectUrl { get; set; }
    public object BankLogo { get; set; }
    public object BankLogoPng { get; set; }
    public object BankName { get; set; }
}

