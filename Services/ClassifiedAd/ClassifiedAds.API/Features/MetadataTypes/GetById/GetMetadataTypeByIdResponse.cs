namespace ClassifiedAds.API.Features.MetadataTypes.GetById;

public class GetMetadataTypeByIdResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public List<GetMetadataTypeByIdValue> Values { get; set; }
}

public class GetMetadataTypeByIdValue
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}