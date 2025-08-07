namespace Identity.API.Features.Accounts.RequestPhoneCode;

public class RequestPhoneCodeResponse
{
    public int CodeTimeOut { get; set; }
    public string Code { get; set; }
}