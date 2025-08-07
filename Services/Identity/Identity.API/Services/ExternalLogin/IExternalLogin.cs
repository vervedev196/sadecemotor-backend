namespace Identity.API.Services.ExternalLogin;

public interface IExternalLogin
{
    Task<(bool status, ExternalUserInformation data)> VerifyToken(string clientId, string token);
}