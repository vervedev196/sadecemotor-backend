namespace Identity.API.Services.ExternalLogin;

public static class ExternalLoginFactory
{
    public static IExternalLogin GetProvider(string providerName)
    {
        if (providerName.ToLower() == "google") return new GoogleLoginService();
        else if (providerName.ToLower() == "apple") return new AppleLoginService();
        else return null;
    }
}