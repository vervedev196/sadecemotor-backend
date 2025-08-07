namespace SadeceMotor.Shared.Services.MsuPayment;

public class MsuPaymentServiceConfig
{
    public string Url { get; set; }
    public bool LogRequest { get; set; }
    public string Merchant { get; set; }
    public string MerchantUser { get; set; }
    public string MerchantPassword { get; set; }
}