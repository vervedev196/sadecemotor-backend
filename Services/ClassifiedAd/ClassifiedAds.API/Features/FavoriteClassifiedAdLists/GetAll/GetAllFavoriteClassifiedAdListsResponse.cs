namespace ClassifiedAds.API.Features.FavoriteClassifiedAdLists.GetAll;

public class GetAllFavoriteClassifiedAdListsResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public bool SmsNotification { get; set; }
    public bool EmailNotification { get; set; }
    public string CoverImage { get; set; }
    public int ListingCount { get; set; }
}