namespace Identity.API.Features.Authentication.RequestCode;

public class RequestCodeResponse(int codeTimeOut)
{
    public int CodeTimeOut { get; } = codeTimeOut;
}