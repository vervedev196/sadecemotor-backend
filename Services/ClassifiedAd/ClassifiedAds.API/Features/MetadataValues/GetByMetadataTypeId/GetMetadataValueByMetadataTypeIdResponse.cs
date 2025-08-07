namespace ClassifiedAds.API.Features.MetadataValues.GetByMetadataTypeId;

public class GetMetadataValueByMetadataTypeIdResponse
{
    public Guid Id { get; set; }
    public string Value { get; set; }
    public int Order { get; set; }
}