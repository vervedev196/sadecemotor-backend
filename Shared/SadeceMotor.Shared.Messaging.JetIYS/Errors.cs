using Newtonsoft.Json;

namespace SadeceMotor.Shared.Messaging.JetIYS;

public class Errors
{
    [JsonProperty("code", NullValueHandling = NullValueHandling.Ignore)]
    public string? Code { get; set; }
    
    [JsonProperty("message", NullValueHandling = NullValueHandling.Ignore)]
    public string? Message { get; set; }
    
    [JsonProperty("location", NullValueHandling = NullValueHandling.Ignore)]
    public string? Location { get; set; }
    
    [JsonProperty("value", NullValueHandling = NullValueHandling.Ignore)]
    public string? Value { get; set; }
    
    [JsonProperty("index", NullValueHandling = NullValueHandling.Ignore)]
    public string? Index { get; set; }
}