using Newtonsoft.Json;

namespace SadeceMotor.Shared.Messaging.JetIYS;

public class ConsentsStatusRequest
{
    [JsonProperty("recipient", NullValueHandling = NullValueHandling.Ignore)]
    public string? Recipient { get; set; }
    
    [JsonProperty("recipientType", NullValueHandling = NullValueHandling.Ignore)]
    public string? RecipientType { get; set; }
    
    [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
    public string? Type { get; set; }
    
    [JsonProperty("reference_id", NullValueHandling = NullValueHandling.Ignore)]
    public string? ReferenceId { get; set; }
}