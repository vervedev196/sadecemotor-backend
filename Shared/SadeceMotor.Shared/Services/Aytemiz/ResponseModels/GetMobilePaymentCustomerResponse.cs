namespace SadeceMotor.Shared.Services.Aytemiz.ResponseModels;

public class GetMobilePaymentCustomerResponse : AytemizServiceResponse
{
    public string MobilePhone { get; set; }
    public string PlateNumber { get; set; }
    public string RegistrationDate { get; set; }
    public string CardNumber { get; set; }
}