namespace SadeceMotor.Shared.Services.Aytemiz.RequestModels;

public class ListMobilePaymentCodesRequest : AytemizAuthConfig
{
    public string MobilePhone { get; set; }
    public int CustomerId { get; set; }

    public ListMobilePaymentCodesRequest()
    {
        
    }

    public ListMobilePaymentCodesRequest(string mobilePhone, int customerId)
    {
        MobilePhone = mobilePhone;
        CustomerId = customerId;
    }
}