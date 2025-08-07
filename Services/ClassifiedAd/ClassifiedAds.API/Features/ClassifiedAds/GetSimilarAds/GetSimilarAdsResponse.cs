using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetSimilarAds;

public class GetSimilarAdsResponse
{
    public Guid Id { get; set; }
    public int ClassifiedAdNumber { get; set; }
    public string Slug { get; set; }
    public string Title { get; set; }
    //public string Description { get; set; }
    public string ImageUrl { get; set; }
    public Money Price { get; set; }
    public GetSimilarAdsCity City { get; set; }
    public List<GetSimilarAdsMetadata> Metadata { get; set; }
    public List<AcceleratePlace> AcceleratePlaces { get; set; }
}

public class GetSimilarAdsCity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}

public class GetSimilarAdsMetadata
{
    public Guid Id { get; set; }
    public Guid MetadataTypeId { get; set; }
    public string MetadataType { get; set; }
    public Guid? MetadataValueId { get; set; }
    public string? MetadataValue { get; set; }
}