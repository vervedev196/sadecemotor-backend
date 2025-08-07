namespace ClassifiedAds.API.Features.MetadataTypes.GetAll;

public class GetAllMetadataTypesResponse
{
    public Guid Id { get; set; }
    public string? GroupName { get; set; }
    public string CategoryName { get; set; }
    public string Name { get; set; }
    public string? Suffix { get; set; }
    public bool HasValues { get; set; }
}