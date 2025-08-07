using Newtonsoft.Json;

namespace SadeceMotor.Shared.Services.Eids.Models;

public class PersonInformationRequest
{
    [JsonProperty("yetkiKodu", NullValueHandling = NullValueHandling.Ignore)]
    public string AuthorizationCode { get; set; }

    [JsonProperty("vergiNo", NullValueHandling = NullValueHandling.Ignore)]
    public string? TaxNumber { get; set; }

    [JsonProperty("gsmNo", NullValueHandling = NullValueHandling.Ignore)]
    public string Phone { get; set; }
}