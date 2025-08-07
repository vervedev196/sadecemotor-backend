using Newtonsoft.Json;

namespace SadeceMotor.Shared.Services.Insider.Models;

public class InsiderPushRequest
{
    [JsonProperty("api_key")]
    public string ApiKey { get; set; }

    [JsonProperty("report_attributes")]
    public List<string> ReportAttributes { get; set; }

    [JsonProperty("notifications")]
    public List<Notification> Notifications { get; set; }
}

public class Notification
{
    [JsonProperty("identifiers")]
    public Identifiers Identifiers { get; set; }

    [JsonProperty("camp_id")]
    public int CampId { get; set; }

    [JsonProperty("camp_name")]
    public string CampName { get; set; }

    [JsonProperty("title")]
    public string Title { get; set; }

    [JsonProperty("message")]
    public string Message { get; set; }

    [JsonProperty("image_url")]
    public string ImageUrl { get; set; }

    [JsonProperty("ttl")]
    public int Ttl { get; set; }

    [JsonProperty("check_optin")]
    public bool CheckOptin { get; set; }

    [JsonProperty("android")]
    public Android Android { get; set; }

    [JsonProperty("ios")]
    public Ios Ios { get; set; }
}

public class Identifiers
{
    [JsonProperty("INSIDER.email")]
    public string InsiderEmail { get; set; }
}

public class Android
{
    [JsonProperty("thread-id")]
    public int ThreadId { get; set; }

    [JsonProperty("sound")]
    public string Sound { get; set; }

    [JsonProperty("deep_link")]
    public DeepLink DeepLink { get; set; }
}

public class Ios
{
    [JsonProperty("thread-id")]
    public int ThreadId { get; set; }

    [JsonProperty("badge")]
    public int Badge { get; set; }

    [JsonProperty("deliver_silently")]
    public bool DeliverSilently { get; set; }

    [JsonProperty("mutable-content")]
    public bool MutableContent { get; set; }

    [JsonProperty("sound")]
    public string Sound { get; set; }

    [JsonProperty("content-available")]
    public bool ContentAvailable { get; set; }

    [JsonProperty("deep_link")]
    public DeepLink DeepLink { get; set; }
}

public class DeepLink
{
    //[JsonProperty("ins_dl_internal")]
    //public string InsDlInternal { get; set; }
    
    [JsonProperty("ins_dl_url_scheme")]
    public string InsDlUrlScheme { get; set; }

    [JsonProperty("link")]
    public string Link { get; set; }
    
    [JsonProperty("scheme_link")]
    public string SchemeLink { get; set; }
}
