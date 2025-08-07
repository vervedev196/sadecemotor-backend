using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetShowcaseList;

public class GetShowcaseListResponse
{
    public Guid Id { get; set; }
    public int ClassifiedAdNumber { get; set; }
    public string Slug { get; set; }
    public string Title { get; set; }
    public string ImageUrl { get; set; }
    public Money Price { get; set; }
    public GetShowcaseListResponseCity City { get; set; }
    public List<GetShowcaseListResponseMetadata> Metadata { get; set; }
    public List<AcceleratePlace> AcceleratePlaces { get; set; }
}

public class GetShowcaseListResponseCity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}

public class GetShowcaseListResponseMetadata
{
    public Guid Id { get; set; }
    public Guid MetadataTypeId { get; set; }
    public string MetadataType { get; set; }
    public Guid MetadataValueId { get; set; }
    public string MetadataValue { get; set; }
}