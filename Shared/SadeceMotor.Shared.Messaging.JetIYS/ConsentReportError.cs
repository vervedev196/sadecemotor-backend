using Newtonsoft.Json;

namespace SadeceMotor.Shared.Messaging.JetIYS;

public class ConsentReportError
{
    [JsonProperty("code", NullValueHandling = NullValueHandling.Ignore)]
    public string Code { get; set; }
    
    [JsonProperty("message", NullValueHandling = NullValueHandling.Ignore)]
    public string Message { get; set; }
}