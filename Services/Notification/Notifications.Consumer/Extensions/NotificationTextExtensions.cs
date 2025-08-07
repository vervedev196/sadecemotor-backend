namespace Notifications.Consumer.Extensions;

public static class NotificationTextExtensions
{
    public static string ReplaceEmailProperties(this string text, string firstName, string classifiedAdTitle,
        List<string>? meta, int classifiedAdNumber, DateTime? approvedAt, decimal price,
        string currency, decimal oldPrice, string imageUrl, string listingUrl)
    {
        return text.Replace("{first_name}", firstName)
            .Replace("{listing_title}", classifiedAdTitle)
            .Replace("{meta_1}", meta is { Count: > 0 } ? meta[0] : "")
            .Replace("{meta_2}", meta is { Count: > 0 } ? meta[1]: "")
            .Replace("{meta_3}", meta is { Count: > 0 } ? meta[2] : "")
            .Replace("{image_url}", imageUrl)
            .Replace("{listing_url}", listingUrl)
            .Replace("{listing_number}", classifiedAdNumber.ToString())
            .Replace("{listing_date}", approvedAt != null ? $"{approvedAt.Value:dd.MM.yyyy hh:mm}" : "")
            .Replace("{listing_price}", price.ToString())
            .Replace("{listing_price_currency}", currency)
            .Replace("{listing_old_price}", oldPrice.ToString());
    }
}