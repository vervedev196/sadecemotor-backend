using System.Security.Cryptography;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Identity.API.Controllers;

[ApiController, Route("configs")]
public class ConfigController : ControllerBase
{
    [HttpGet, Route("apple-private-key")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        const string aud = "https://appleid.apple.com";

        const string kid = "HRD7RRK9YP"; // Key ID
        const string iss = "2D4LGT52FW"; // Team ID
        const string sub = "com.sadecemotor.iosdev"; // Client ID (Service ID)
        const string privateKey = "MIGTAgEAMBMGByqGSM49AgEGCCqGSM49AwEHBHkwdwIBAQQgbZBbaV9kVtBP8O3edGBPMQM9yjqaq4twmO3YkLPDqe+gCgYIKoZIzj0DAQehRANCAATSp/81Lx3FcfWZHDDhsErKxTekrhNRYNG5saJiDGTAVPTaaKpb0vNYogjwpe7nBpYB12ZvMHvdcA4O6Qf8Vfq/"; // Private Key (Base64 Encode)
        var now = DateTime.UtcNow;
        var ecdsa = ECDsa.Create();
        ecdsa?.ImportPkcs8PrivateKey(Convert.FromBase64String(privateKey), out _);
        
        var securityKey = new ECDsaSecurityKey(ecdsa)
        {
            KeyId = kid
        };
        
        var handler = new JsonWebTokenHandler();
        var token = handler.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = iss,
            Audience = aud,
            Claims = new Dictionary<string, object> {{"sub", sub}},
            Expires = now.AddMonths(6), // expiry can be a maximum of 6 months - generate one per request or re-use until expiration
            IssuedAt = now,
            NotBefore = now,
            SigningCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.EcdsaSha256)
        });
        return Ok(token);
    }
}
