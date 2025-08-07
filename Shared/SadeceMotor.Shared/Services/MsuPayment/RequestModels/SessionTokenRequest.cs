namespace SadeceMotor.Shared.Services.MsuPayment.RequestModels;

public class SessionTokenRequest(Guid paymentId) : MsuAuthModel
{
    private string Action => "SESSIONTOKEN";
    
    private string SessionType => "PAYMENTSESSION"; // Default value for SessionType
    private string Currency  => "TRY"; // Default value for Currency


    private string Customer { get; set; }
    private string CustomerPhone { get; set; }
    private string CustomerEmail { get; set; }
    public Guid MerchantPaymentId { get; set; } = paymentId;
    private decimal Amount { get; set; }
    private string ReturnUrl { get; set; }
    private ExtraData Extra { get; set; }

    public void SetCustomer(string customer, string customerPhone, string customerEmail)
    {
        Customer = customer;
        CustomerPhone = customerPhone;
        CustomerEmail = customerEmail;
    }

    public void SetReturnUrl(string returnUrl)
    {
        ReturnUrl = returnUrl;
    }

    public void SetAmount(decimal amount)
    {
        Amount = amount;
    }

    public void SetSaveCard(bool saveCard)
    {
        Extra = new ExtraData
        {
            SaveCard = saveCard ? "YES" : "NO"
        };
    }
    
    public FormUrlEncodedContent GetRequestModel()
    {
        var formData = new Dictionary<string, string>
        {
            { "ACTION", Action },
            { "MERCHANT", Merchant },
            { "MERCHANTUSER", MerchantUser },
            { "MERCHANTPASSWORD", MerchantPassword },
            { "CUSTOMER", Customer },
            { "CUSTOMERPHONE", CustomerPhone },
            { "CUSTOMEREMAIL", CustomerEmail },
            { "SESSIONTYPE", SessionType },
            { "MERCHANTPAYMENTID", MerchantPaymentId.ToString() },
            { "AMOUNT", Amount.ToString("F2") }, // Format amount as decimal
            { "CURRENCY", Currency },
            { "RETURNURL", ReturnUrl },
            { "EXTRA", System.Text.Json.JsonSerializer.Serialize(Extra) }
        };
        
        return new FormUrlEncodedContent(formData);
    }
}

public class ExtraData
{
    public string SaveCard { get; set; }
}