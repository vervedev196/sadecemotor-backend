using Newtonsoft.Json;

namespace SadeceMotor.Shared.Messaging.JetIYS;

public class IysStatus
{
    [JsonProperty("status", NullValueHandling = NullValueHandling.Ignore)]
    public string? Status { get; set; }
    
    [JsonProperty("source", NullValueHandling = NullValueHandling.Ignore)]
    public string? Source { get; set; }
    
    [JsonProperty("permission_status", NullValueHandling = NullValueHandling.Ignore)]
    public string? PermissionStatus { get; set; }
    
    [JsonProperty("consent_date", NullValueHandling = NullValueHandling.Ignore)]
    public string? ConsentDate { get; set; }
}