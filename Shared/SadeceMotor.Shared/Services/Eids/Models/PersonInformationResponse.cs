using Newtonsoft.Json;

namespace SadeceMotor.Shared.Services.Eids.Models;

public class PersonInformationResponse
{
    [JsonProperty("ad", NullValueHandling = NullValueHandling.Ignore)]
    public string FirstName { get; set; }

    [JsonProperty("soyad", NullValueHandling = NullValueHandling.Ignore)]
    public string LastName { get; set; }

    [JsonProperty("kullaniciKodu", NullValueHandling = NullValueHandling.Ignore)]
    public Guid UserCode { get; set; }

    [JsonProperty("hataMesaji", NullValueHandling = NullValueHandling.Ignore)]
    public string ErrorMessage { get; set; }

    [JsonProperty("hataKodu", NullValueHandling = NullValueHandling.Ignore)]
    public string ErrorCode { get; set; }
}