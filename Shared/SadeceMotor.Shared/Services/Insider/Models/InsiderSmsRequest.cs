using Newtonsoft.Json;

namespace SadeceMotor.Shared.Services.Insider.Models;

public class InsiderSmsRequest
{
    [JsonProperty("to")]
    public string? To { get; set; }
    
    [JsonProperty("content")]
    public string? Content { get; set; }
}