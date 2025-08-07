using Newtonsoft.Json;

namespace SadeceMotor.Shared.Messaging.JetIYS;

public class ConsentReportResponse
{
    [JsonProperty("requestId", NullValueHandling = NullValueHandling.Ignore)]
    public string RequestId { get; set; }
    
    [JsonProperty("result", NullValueHandling = NullValueHandling.Ignore)]
    public ConsentReportResult[] Result { get; set; }
    
    [JsonProperty("reportStatus", NullValueHandling = NullValueHandling.Ignore)]
    public int ReportStatus { get; set; }
    
    [JsonProperty("reportStatusDesc", NullValueHandling = NullValueHandling.Ignore)]
    public string ReportStatusDescription { get; set; }
}