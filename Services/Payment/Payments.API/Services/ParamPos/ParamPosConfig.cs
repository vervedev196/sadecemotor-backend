namespace Payments.API.Services.ParamPos;

public class ParamPosAuth
{
    public string Code { get; set; }
    public string Guid { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public string RedirectUrl { get; set; }
}