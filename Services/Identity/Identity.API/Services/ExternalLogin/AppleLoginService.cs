using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;

namespace Identity.API.Services.ExternalLogin;

public class AppleLoginService : IExternalLogin
    {
        private readonly JwtSecurityTokenHandler _tokenHandler = new JwtSecurityTokenHandler();
        private readonly HttpClient _httpClient = new HttpClient();

        public async Task<(bool status, ExternalUserInformation data)> VerifyToken(string clientId, string token)
        {
            var deserializedToken = _tokenHandler.ReadJwtToken(token);
            var claims = deserializedToken.Claims?.ToList();
            if (claims == null) return (false, null);
            SecurityKey publicKey;
            SecurityToken validatedToken;

            var expClaim = claims.Find(x => x.Type == ClaimConstants.Expiration)?.Value;
            var expirationTime = DateTimeOffset.FromUnixTimeSeconds(long.Parse(expClaim)).DateTime;

            if (expirationTime < DateTime.UtcNow)
            {
                throw new SecurityTokenExpiredException("Expired token");
            }

            var applePublicKeys = _httpClient.GetAsync("https://appleid.apple.com/auth/keys");
            var keyset = new JsonWebKeySet(await applePublicKeys.Result.Content.ReadAsStringAsync());

            publicKey = keyset.Keys.FirstOrDefault(x => x.Kid == deserializedToken.Header.Kid);

            var validationParameters = new TokenValidationParameters
            {
                ValidIssuer = "https://appleid.apple.com",
                IssuerSigningKey = publicKey,
                ValidAudience = clientId,
            };

            ClaimsPrincipal principal;
            try
            {
                principal = _tokenHandler.ValidateToken(token, validationParameters, out validatedToken);
            }
            catch (Exception e)
            {
                System.Console.WriteLine(e.Message);
                return (false, null);
            }
            if (principal == null || !principal.Identity.IsAuthenticated) return (false, null);
            var email = claims.Find(x => x.Type == ClaimConstants.Email)?.Value;
            var emailVerified = claims.Find(x => x.Type == ClaimConstants.EmailVerified)?.Value;
            var sub = claims.Find(x => x.Type == ClaimConstants.Sub)?.Value;
            var authTime = claims.Find(x => x.Type == ClaimConstants.AuthenticationTime)?.Value;
            var timeOfAuthentication = DateTimeOffset.FromUnixTimeSeconds(long.Parse(authTime)).DateTime;

            var userInformation = new ExternalUserInformation
            {
                Email = email,
                EmailVerified = bool.Parse(emailVerified),
                ExternalUserId = sub,
                TimeOfAuthentication = timeOfAuthentication
            };
            return (true, userInformation);
        }
    }

    /// <summary>
    /// JSON Web Token Claims constants.
    /// </summary>
    public static class ClaimConstants
    {
        internal const string Issuer = "iss";
        internal const string IssuedAt = "iat";
        internal const string Expiration = "exp";
        internal const string Audience = "aud";
        internal const string Sub = "sub";
        internal const string KeyId = "kid";

        internal const string Email = "email";
        internal const string EmailVerified = "email_verified";
        internal const string AuthenticationTime = "auth_time";
    }