using Newtonsoft.Json;

namespace SadeceMotor.Shared.Services.Insider.Models;

public class Content
{
    [JsonProperty("type")]
    public string Type { get; set; }

    [JsonProperty("value")]
    public string Value { get; set; }
}

public class From
{
    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("email")]
    public string Email { get; set; }
}

public class InsiderEmailRequest
{
    [JsonProperty("subject")]
    public string Subject { get; set; }

    [JsonProperty("tos")]
    public List<To> Tos { get; set; }

    [JsonProperty("from")]
    public From From { get; set; }

    [JsonProperty("content")]
    public List<Content> Content { get; set; }

    [JsonProperty("dynamic_fields")]
    public Dictionary<string, string> DynamicFields { get; set; }
}

public class To
{
    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("email")]
    public string Email { get; set; }
}