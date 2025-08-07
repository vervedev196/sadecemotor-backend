using Google.Apis.Auth;

namespace Identity.API.Services.ExternalLogin;

public class GoogleLoginService() : IExternalLogin
{
    public async Task<(bool status, ExternalUserInformation data)> VerifyToken(string clientId, string idToken)
    {
        try
        {
            var settings = new GoogleJsonWebSignature.ValidationSettings()
            {
                Audience = new List<string>() { clientId }
            };

            var payload = await GoogleJsonWebSignature.ValidateAsync(idToken, settings);

            return (true, new ExternalUserInformation()
            {
                Email = payload.Email,
                EmailVerified = payload.EmailVerified,
                TimeOfAuthentication = DateTime.Now.AddMilliseconds(payload.ExpirationTimeSeconds ?? 0),
                ExternalUserId = payload.Subject,
                FirstName = payload.Name,
                LastName = payload.FamilyName
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return (false, null);
        }
    }
}