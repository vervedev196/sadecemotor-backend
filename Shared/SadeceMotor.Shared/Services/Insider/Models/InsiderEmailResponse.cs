using Newtonsoft.Json;

namespace SadeceMotor.Shared.Services.Insider.Models;

public class InsiderEmailResponse
{
    [JsonProperty("message_id")]
    public string MessageId { get; set; }

    [JsonProperty("status_message")]
    public string StatusMessage { get; set; }
}