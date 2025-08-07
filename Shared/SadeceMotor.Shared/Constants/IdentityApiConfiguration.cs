namespace SadeceMotor.Shared.Constants;

public sealed class ApiConfigurationConstants
{
    public const string Name = "SadeceMotor";
    public const string DisplayName = "Sadece Motor";
    public static List<string> Claims = ["role"];
    
    public static string Description => ApiConfiguration.Description.ToString();
    public static string IdentityUrl => ApiConfiguration.IdentityUrl.ToString();
    public static string IdentityGrpcUrl => ApiConfiguration.IdentityGrpcUrl.ToString();
    public static string ClassifiedAdUrl => ApiConfiguration.ClassifiedAdUrl.ToString();
    public static string ClassifiedAdGrpcUrl => ApiConfiguration.ClassifiedAdGrpcUrl.ToString();
    public static string ContentUrl => ApiConfiguration.ContentUrl.ToString();
    public static string SocialUrl => ApiConfiguration.SocialUrl.ToString();
    public static string PaymentUrl => ApiConfiguration.PaymentUrl.ToString();
    public static string PaymentGrpcUrl => ApiConfiguration.PaymentGrpcUrl.ToString();
    public static string NotificationUrl => ApiConfiguration.NotificationUrl.ToString();
    public static string ManagementUrl => ApiConfiguration.ManagementUrl.ToString();
    public static string WebUrl => ApiConfiguration.WebUrl.ToString();
    public static string MarketplaceUrl => ApiConfiguration.MarketplaceUrl.ToString();
    
}

/*

   
   preprod-sm-class-grpc.sadecemotor.com +
   
   preprod-sm-cms.sadecemotor.com
   
   preprod-sm-content.sadecemotor.com +
   
   preprod-sm-identity-grpc.sadecemotor.com +
   
   preprod-sm-identity.sadecemotor.com +
   
   preprod-sm-listings-cron.sadecemotor.com
   
   preprod-sm-listings.sadecemotor.com +
   
   preprod-sm-notification.sadecemotor.com +
   
   preprod-sm-payment.sadecemotor.com +
   
   preprod-sm-payments-grpc.sadecemotor.com + 
   
   preprod-sm-social.sadecemotor.com +
   
   preprod.sadecemotor.com + 
   
   preprod-sm-marketplace.sadecemotor.com
 */

public sealed class ApiConfiguration
{
    public static ApiConfiguration Description =
        new ApiConfiguration("Description", "Development", "Development", "PreProduction", "Production");

    public static ApiConfiguration IdentityUrl = new (
        "Identity", 
        "https://localhost:7068",
        "https://dev-sm-identity.sadecemotor.com",
        "https://preprod-sm-identity.sadecemotor.com",
        "https://sm-identity.sadecemotor.com");
    
    public static ApiConfiguration IdentityGrpcUrl = new (
        "Identity.Grpc", 
        "https://localhost:7059",
        "https://dev-sm-identity-grpc.sadecemotor.com",
        "https://preprod-sm-identity-grpc.sadecemotor.com",
        "https://sm-identity-grpc.sadecemotor.com");

    public static ApiConfiguration ClassifiedAdUrl = new (
        "ClassifiedAd", 
        "https://localhost:7114",
        "https://dev-sm-listings.sadecemotor.com",
        "https://preprod-sm-listings.sadecemotor.com",
        "https://sm-listings.sadecemotor.com");
    
    public static ApiConfiguration ClassifiedAdGrpcUrl = new (
        "ClassifiedAd.Grpc", 
        "https://localhost:7276",
        "https://dev-sm-listings-grpc.sadecemotor.com",
        "https://preprod-sm-listings-grpc.sadecemotor.com",
        "https://sm-listings-grpc.sadecemotor.com");

    public static ApiConfiguration ContentUrl = new (
        "Content", 
        "http://localhost:5248",
        "https://dev-sm-content.sadecemotor.com", 
        "https://preprod-sm-content.sadecemotor.com", 
        "https://sm-content.sadecemotor.com");

    public static ApiConfiguration SocialUrl = new (
        "Social", 
        "http://localhost:5297",
        "https://dev-sm-social.sadecemotor.com", 
        "https://preprod-sm-social.sadecemotor.com", 
        "https://sm-social.sadecemotor.com");

    public static ApiConfiguration PaymentUrl = new (
        "Payment", "https://localhost:7183",
        "https://dev-sm-payment.sadecemotor.com", 
        "https://preprod-sm-payment.sadecemotor.com", 
        "https://sm-payment.sadecemotor.com");
    
    public static ApiConfiguration PaymentGrpcUrl = new (
        "Payment.Grpc", "https://localhost:7177",
        "https://dev-sm-payment-grpc.sadecemotor.com", 
        "https://preprod-sm-payment-grpc.sadecemotor.com", 
        "https://sm-payment-grpc.sadecemotor.com");

    public static ApiConfiguration NotificationUrl = new (
        "Notification", "https://localhost:7024",
        "https://dev-sm-notification.sadecemotor.com",
        "https://preprod-sm-notification.sadecemotor.com",
        "https://sm-notification.sadecemotor.com");
    
    public static ApiConfiguration ManagementUrl = new (
        "Management", "https://localhost:7280",
        "https://dev-sm-management.sadecemotor.com", 
        "https://preprod-sm-management.sadecemotor.com",
        "https://sm-management.sadecemotor.com");

    public static ApiConfiguration WebUrl = new (
        "Web", 
        "https://dev.sadecemotor.com",
        "https://dev.sadecemotor.com", 
        "https://preprod.sadecemotor.com", 
        "https://www.sadecemotor.com");

    public static ApiConfiguration MarketplaceUrl = new (
        "Marketplace", "https://localhost:7014",
        "https://dev-sm-marketplace.sadecemotor.com",
        "https://preprod-sm-marketplace.sadecemotor.com",
        "https://sm-marketplace.sadecemotor.com");


    private string ValueName { get; }
    private string DebugValue { get; }
    private string DevelopmentValue { get; }
    private string PreProductionValue { get; }
    private string ProductionValue { get; }

    public ApiConfiguration(string valueName, string debugValue, string developmentValue, string preProductionValue, string productionUrl)
    {
        ValueName = valueName;
        DebugValue = debugValue;
        DevelopmentValue = developmentValue;
        PreProductionValue = preProductionValue;
        ProductionValue = productionUrl;
    }

    public override string ToString()
    {
#if DEBUG
        var environment = "Debug";
#else
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ??
                          Environment.GetEnvironmentVariable("RELEASE_TYPE");
#endif
        
        if (string.IsNullOrEmpty(environment)) throw new Exception("Environment variable not found");

        return environment switch
        {
            "Debug" => DebugValue,
            "Development" => DevelopmentValue,
            "PreProduction" => PreProductionValue,
            "Production" => ProductionValue,
            _ => DebugValue
        };
    }
}