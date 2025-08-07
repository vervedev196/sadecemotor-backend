using ClassifiedAds.Data.Relational.ValueObjects;

namespace ClassifiedAds.API.Features.ClassifiedAds.LatestDraft;

public class LatestDraftAdsResponse
{
    public Guid Id { get; set; }
    public string? ImageUrl { get; set; }
    public string Title { get; set; }
    public Money Price { get; set; }
    public string City { get; set; }
    public List<string> Metadata { get; set; }
}
