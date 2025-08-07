using Newtonsoft.Json;

namespace SadeceMotor.Shared.Messaging.JetIYS;

public class AccessTokenResponse
{
    [JsonProperty("access_token", NullValueHandling = NullValueHandling.Ignore)]
    public string? AccessToken { get; set; }

    [JsonProperty("refresh_token", NullValueHandling = NullValueHandling.Ignore)]
    public string? RefreshToken { get; set; }

    [JsonProperty("expires_in", NullValueHandling = NullValueHandling.Ignore)]
    public int ExpiresIn { get; set; }

    [JsonProperty("refresh_expires_in", NullValueHandling = NullValueHandling.Ignore)]
    public int RefreshExpiresIn { get; set; }

    [JsonProperty("token_type", NullValueHandling = NullValueHandling.Ignore)]
    public string? TokenType { get; set; }
}