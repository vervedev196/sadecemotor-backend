namespace ClassifiedAds.API.Features.Conversations.GetAll;

public class GetAllConversationsResponse
{
    public Guid Id { get; set; }
    public Guid ClassifiedAdId { get; set; }
    public Guid ClassifiedAdAccountId { get; set; }
    public Guid FromAccountId { get; set; }
    public string ListingImageUrl { get; set; }
    public string ListingTitle { get; set; }
    public string AccountImageUrl { get; set; }
    public string AccountUserName { get; set; }
    public int UnReadCount { get; set; }
}