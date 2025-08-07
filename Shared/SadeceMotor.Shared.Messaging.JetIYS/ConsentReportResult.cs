using Newtonsoft.Json;

namespace SadeceMotor.Shared.Messaging.JetIYS;

public class ConsentReportResult
{
    [JsonProperty("status", NullValueHandling = NullValueHandling.Ignore)]
    public string Status { get; set; }
    
    [JsonProperty("index", NullValueHandling = NullValueHandling.Ignore)]
    public int Index { get; set; }
    
    [JsonProperty("recipient", NullValueHandling = NullValueHandling.Ignore)]
    public string Recipient { get; set; }
    
    [JsonProperty("recipient_type", NullValueHandling = NullValueHandling.Ignore)]
    public string RecipientType { get; set; }
    
    [JsonProperty("source", NullValueHandling = NullValueHandling.Ignore)]
    public string Source { get; set; }
    
    [JsonProperty("permission_status", NullValueHandling = NullValueHandling.Ignore)]
    public string PermissionStatus { get; set; }
    
    [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
    public string Type { get; set; }
    
    [JsonProperty("reference_id", NullValueHandling = NullValueHandling.Ignore)]
    public string ReferenceId { get; set; }
    
    [JsonProperty("error", NullValueHandling = NullValueHandling.Ignore)]
    public ConsentReportError Error { get; set; }
}