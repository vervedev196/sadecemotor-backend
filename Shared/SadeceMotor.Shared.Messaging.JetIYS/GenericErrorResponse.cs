using Newtonsoft.Json;

namespace SadeceMotor.Shared.Messaging.JetIYS;

public class GenericErrorResponse
{
    [JsonProperty("errors", NullValueHandling = NullValueHandling.Ignore)]
    public Errors[]? Errors { get; set; }
}