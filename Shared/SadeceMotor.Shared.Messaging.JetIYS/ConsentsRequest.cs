using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace SadeceMotor.Shared.Messaging.JetIYS;

public class ConsentsRequest
{
    [JsonProperty("consentDate", NullValueHandling = NullValueHandling.Ignore)]
    public string? ConsentDate { get; set; }
    
    [JsonProperty("source", NullValueHandling = NullValueHandling.Ignore)]
    [JsonConverter(typeof(StringEnumConverter))]
    public ConsentSourceTypes? Source { get; set; }
    
    [JsonProperty("recipient", NullValueHandling = NullValueHandling.Ignore)]
    public string? Recipient { get; set; }
    
    [JsonProperty("recipientType", NullValueHandling = NullValueHandling.Ignore)]
    [JsonConverter(typeof(StringEnumConverter))]
    public ConsentRecipientTypes? RecipientType { get; set; }
    
    [JsonProperty("status", NullValueHandling = NullValueHandling.Ignore)]
    [JsonConverter(typeof(StringEnumConverter))]
    public ConsentStatusTypes? Status { get; set; }
    
    [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
    [JsonConverter(typeof(StringEnumConverter))]
    public ConsentChannelType? Type { get; set; }
    
    [JsonProperty("retailerCode", NullValueHandling = NullValueHandling.Include)]
    public int? RetailerCode { get; set; }
    
    [JsonProperty("retailerAccess", NullValueHandling = NullValueHandling.Ignore)]
    public int[]? RetailerAccess { get; set; }
    
    [JsonProperty("reference_id", NullValueHandling = NullValueHandling.Ignore)]
    public string? ReferenceId { get; set; }
}