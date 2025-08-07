using Newtonsoft.Json;

namespace SadeceMotor.Shared.Messaging.JetIYS;

public class AccessTokenErrorResponse
{
    [JsonProperty("error", NullValueHandling = NullValueHandling.Ignore)]
    public string? Error { get; set; }

    [JsonProperty("error_description", NullValueHandling = NullValueHandling.Ignore)]
    public string? ErrorDescription { get; set; }
}