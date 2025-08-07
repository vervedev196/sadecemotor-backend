namespace Social.API.Features.Accounts.GetMyListings;

public class GetMyListingsResponse
{
    public Guid Id { get; set; }
    public string? Title { get; set; }
    public int ClassifiedAdNumber { get; set; }
    public string? Url { get; set; }
    public List<string>? Images { get; set; }
    public List<string>? Tags { get; set; }
    public decimal Price { get; set; }
    public string? Currency { get; set; }
    public string? Slug { get; set; }
}