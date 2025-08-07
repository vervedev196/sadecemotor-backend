using Newtonsoft.Json;

namespace SadeceMotor.Shared.Services.MsuPayment.RequestModels;

public class MsuAuthModel
{
    protected string Merchant { get; set; }
    protected string MerchantUser { get; set; }
    protected string MerchantPassword { get; set; }
    
    public void SetMerchant(string merchantUser, string merchantPassword, string merchant)
    {
        MerchantUser = merchantUser;
        MerchantPassword = merchantPassword;
        Merchant = merchant;
    }

    public string GetRequestObject()
    {
        return JsonConvert.SerializeObject(this);
    }
}