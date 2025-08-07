namespace Identity.API.Features.Aytemiz.CheckAytemizCustomer;

public class CheckAytemizCustomerResponse
{
    public string MobilePhone { get; set; }
    public string PlateNumber { get; set; }
    public DateTime? RegistrationDate { get; set; }
    public string CardNumber { get; set; }
}