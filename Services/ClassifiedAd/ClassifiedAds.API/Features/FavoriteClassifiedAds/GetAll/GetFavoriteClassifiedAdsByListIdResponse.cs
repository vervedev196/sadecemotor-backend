using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAds.GetAll;

public class GetFavoriteClassifiedAdsByListIdResponse
{
    public Guid Id { get; set; }
    public string ClassifiedAdNumber { get; set; }
    public string Title { get; set; }
    public string Slug { get; set; }
    public string ImageUrl { get; set; }
    public string ShareUrl { get; set; }
    public Money Price { get; set; }
    public string Location { get; set; }
    public ClassifiedAdStatusType Status { get; set; }
    public List<GetFavoriteClassifiedAdsMetadataModel> Metadata { get; set; }
}

public class GetFavoriteClassifiedAdsMetadataModel
{
    public Guid MetadataTypeId { get; set; }
    public string MetadataType { get; set; }
    public string MetadataValue { get; set; }
}