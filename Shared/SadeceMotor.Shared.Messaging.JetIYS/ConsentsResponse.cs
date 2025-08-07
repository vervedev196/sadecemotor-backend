using Newtonsoft.Json;

namespace SadeceMotor.Shared.Messaging.JetIYS;

public class ConsentsResponse
{
    [JsonProperty("transactionId", NullValueHandling = NullValueHandling.Ignore)]
    public string? TransactionId { get; set; }
    
    [JsonProperty("creationDate", NullValueHandling = NullValueHandling.Ignore)]
    public string? CreationDate { get; set; }
    
    [JsonProperty("reference_id", NullValueHandling = NullValueHandling.Ignore)]
    public string? ReferenceId { get; set; }
}

