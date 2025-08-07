namespace Identity.API.Features.Authentication.Register;

public class RegisterResponse
{
    public int CodeTimeOut { get; set; }
    public Guid AccountId { get; set; }
}