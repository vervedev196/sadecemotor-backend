namespace SadeceMotor.Shared.Services.MsuPayment.RequestModels;

public class PreAuthWithSavedCardRequest(Guid merchantPaymentId) : MsuAuthModel
{
    public string Action => "PREAUTH";
    public string SessionToken { get; private set; }

    private string Currency  => "TRY"; // Default value for Currency
    private string Customer { get; set; }
    private Guid MerchantPaymentId { get; } = merchantPaymentId;
    private decimal Amount { get; set; }
    private string CardToken { get; set; }


    public void SetCustomer(string customer)
    {
        Customer = customer;
    }

    public void SetAmount(decimal amount)
    {
        Amount = amount;
    }

    public void SetCardToken(string cardToken)
    {
        CardToken = cardToken;
    }

    public void SetSessionToken(string sessionToken)
    {
        SessionToken = sessionToken;
    }
    
    public FormUrlEncodedContent GetRequestModel()
    {
        return new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("ACTION", Action),
            new KeyValuePair<string, string>("MERCHANT", Merchant),
            new KeyValuePair<string, string>("MERCHANTUSER", MerchantUser),
            new KeyValuePair<string, string>("MERCHANTPASSWORD", MerchantPassword),
            new KeyValuePair<string, string>("CUSTOMER", Customer),
            new KeyValuePair<string, string>("MERCHANTPAYMENTID", MerchantPaymentId.ToString()),
            new KeyValuePair<string, string>("AMOUNT", Amount.ToString("F2")),
            new KeyValuePair<string, string>("CURRENCY", Currency),
            new KeyValuePair<string, string>("cardToken", CardToken),
        });
    }
    
}