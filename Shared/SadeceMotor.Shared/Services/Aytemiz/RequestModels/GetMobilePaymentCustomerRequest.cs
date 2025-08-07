namespace SadeceMotor.Shared.Services.Aytemiz.RequestModels;

public class GetMobilePaymentCustomerRequest : AytemizAuthConfig
{
    public string Mobile { get; protected set; }

    public GetMobilePaymentCustomerRequest(string mobile)
    {
        Mobile = mobile;
    }
}