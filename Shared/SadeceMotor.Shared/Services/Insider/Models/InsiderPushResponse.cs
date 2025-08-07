using Newtonsoft.Json;

namespace SadeceMotor.Shared.Services.Insider.Models;

public class InsiderPushResponse
{
    [JsonProperty("successes")]
    public List<Success>? Successes { get; set; }

    [JsonProperty("errors")]
    public Errors? Errors { get; set; }
    
    [JsonProperty("error")]
    public string? Error { get; set; }
    
    [JsonProperty("message")]
    public string? Message { get; set; }
}

public class Success
{
    [JsonProperty("INSIDER.device_token")]
    public string InsiderDeviceToken { get; set; }

    [JsonProperty("INSIDER.email")]
    public string InsiderEmail { get; set; }

    [JsonProperty("INSIDER.environment")]
    public string InsiderEnvironment { get; set; }

    [JsonProperty("INSIDER.insider_id")]
    public string InsiderInsiderId { get; set; }

    [JsonProperty("INSIDER.language")]
    public string InsiderLanguage { get; set; }

    [JsonProperty("INSIDER.udid")]
    public string InsiderUdid { get; set; }
}

public class Errors
{
    [JsonProperty("NoUserFound")]
    public List<NoUserFound> NoUserFound { get; set; }
}

public class NoUserFound
{
    [JsonProperty("INSIDER.email")]
    public string InsiderEmail { get; set; }
}
