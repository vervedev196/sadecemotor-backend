namespace Identity.API.Services.ExternalLogin;

public class ExternalLoginSettingModel
{
    public string Provider { get; set; }
    public string GoogleClientId { get; set; }
    public string AppleClientId { get; set; }
    public string WebClientId { get; set; }
}