using Newtonsoft.Json;

namespace SadeceMotor.Shared.Messaging.JetIYS;

public class ConsentsStatusResponse
{
    [JsonProperty("requestId", NullValueHandling = NullValueHandling.Ignore)]
    public string? RequestId { get; set; }
    
    [JsonProperty("iys", NullValueHandling = NullValueHandling.Ignore)]
    public IysStatus? IysStatus { get; set; }
}