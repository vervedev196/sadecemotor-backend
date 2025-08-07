namespace SadeceMotor.Shared.Services.MsuPayment.RequestModels;

public class QueryCardRequest(string customer) : MsuAuthModel
{
    private string Action => "QUERYCARD";
    private string Customer { get; } = customer;


    public FormUrlEncodedContent GetRequestModel()
    {
        return new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("ACTION", Action),
            new KeyValuePair<string, string>("MERCHANT", Merchant),
            new KeyValuePair<string, string>("MERCHANTUSER", MerchantUser),
            new KeyValuePair<string, string>("MERCHANTPASSWORD", MerchantPassword),
            new KeyValuePair<string, string>("CUSTOMER", Customer)
        });
    }
}
