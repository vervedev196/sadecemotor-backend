namespace ClassifiedAds.API.Features.Conversations.Get;

public class GetConversationResponse
{
    public Guid Id { get; set; }
    public Guid ClassifiedAdId { get; set; }
    public Guid ClassifiedAdAccountId { get; set; }
    public string ClassifiedAdSlug { get; set; }
    public Guid FromAccountId { get; set; }
    public string ListingImageUrl { get; set; }
    public string ListingTitle { get; set; }
    public string AccountImageUrl { get; set; }
    public string AccountUserName { get; set; }
}