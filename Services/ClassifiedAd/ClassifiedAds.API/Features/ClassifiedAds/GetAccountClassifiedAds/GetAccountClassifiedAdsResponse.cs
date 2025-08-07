using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;
using Newtonsoft.Json;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetAccountClassifiedAds;

public class GetAccountClassifiedAdsResponse
{
    public Guid Id { get; set; }
    public string ClassifiedAdNumber { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Slug { get; set; }
    public string ImageUrl { get; set; }
    public CategoryType CategoryType { get; set; }
    public string CategoryName { get; set; }
    public Money Price { get; set; }
    public string Location { get; set; }
    public DateTime? PublicationDate { get; set; }
    public DateTime? UnPublishDate { get; set; }
    public DateTime? PublicationEndDate { get; set; }
    public int PublicationEndDay { get; set; }
    public int ImpressionCount { get; set; }
    public int FavoriteCount { get; set; }
    public int ConversationCount { get; set; }
    public string Reason { get; set; }
    public ClassifiedAdStatusType Status { get; set; }
    public bool HasEditReview { get; set; }
    public List<GetAccountClassifiedAdMetadataModel> Metadata { get; set; }
}

public class GetAccountClassifiedAdMetadataModel
{
    public Guid MetadataTypeId { get; set; }
    public string MetadataType { get; set; }
    public string MetadataValue { get; set; }
}