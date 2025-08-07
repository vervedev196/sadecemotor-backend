using Newtonsoft.Json;

namespace SadeceMotor.Shared.Messaging.JetIYS;

public class AccessTokenRequest(string? username, string? password)
{
    [JsonProperty("username", NullValueHandling = NullValueHandling.Ignore)]
    public string? Username { get; } = username;

    [JsonProperty("password", NullValueHandling = NullValueHandling.Ignore)]
    public string? Password { get; } = password;

    [JsonProperty("grant_type", NullValueHandling = NullValueHandling.Ignore)]
    public string GrantType { get; } = "password";
}