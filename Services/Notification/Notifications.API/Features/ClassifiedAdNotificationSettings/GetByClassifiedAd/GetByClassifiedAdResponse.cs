namespace Notifications.API.Features.ClassifiedAdNotificationSettings.GetByClassifiedAd;

public class GetByClassifiedAdResponse
{
    public bool EmailNotification { get; set; }
    public bool PushNotification { get; set; }
    public bool HasPriceLimit { get; set; }
    public decimal? PriceLimit { get; set; }
    public bool IsEnabled { get; set; }
}