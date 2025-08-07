namespace ClassifiedAds.API.Features.MetadataValues.GetById;

public class GetMetadataValueByIdResponse
{
    public Guid Id { get; set; }
    public string Value { get; set; }
    public int Order { get; set; }
}