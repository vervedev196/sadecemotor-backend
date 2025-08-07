namespace ClassifiedAds.API.Features.MetadataTypes.Create;

public class CreateMetadataTypeResponse
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }
    public string Name { get; set; }
}