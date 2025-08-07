using Newtonsoft.Json;

namespace SadeceMotor.Shared.Services.MsuPayment.RequestModels;

public class PreAuthWithNewCardRequest(string sessionToken) : MsuAuthModel
{
    public string Action => "PREAUTH";
    public string SessionToken => sessionToken;
    private string CardOwner { get; set; }
    private string Pan { get; set; }
    private int ExpiryMonth { get; set; }
    private int ExpiryYear { get; set; }
    private int CVV { get; set; }

    public void SetCard(string cardOwner, string pan, int cvv, int expiryMonth, int expiryYear)
    {
        CardOwner = cardOwner;
        Pan = pan;
        CVV = cvv;
        ExpiryMonth = expiryMonth;
        ExpiryYear = expiryYear;
    } 
    
    public FormUrlEncodedContent GetRequestModel()
    {
        return new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("ACTION", Action),
            new KeyValuePair<string, string>("MERCHANT", Merchant),
            new KeyValuePair<string, string>("MERCHANTUSER", MerchantUser),
            new KeyValuePair<string, string>("MERCHANTPASSWORD", MerchantPassword),
            new KeyValuePair<string, string>("cardOwner", CardOwner),
            new KeyValuePair<string, string>("pan", Pan),
            new KeyValuePair<string, string>("expiryMonth", ExpiryMonth.ToString().PadLeft(2, '0')),
            new KeyValuePair<string, string>("expiryYear", ExpiryYear.ToString().PadLeft(2, '0')),
            new KeyValuePair<string, string>("cvv", CVV.ToString()),
        });
    }

    public string GetJson()
    {
        var obj = new
        {
            Action,
            SessionToken,
            CardOwner,
            Pan = $"{Pan?[..4]}********{Pan?[12..16]}",
            ExpiryMonth,
            ExpiryYear,
            CVV,
            Merchant,
            MerchantUser,
            MerchantPassword
        };

        return JsonConvert.SerializeObject(obj);
    }
}

