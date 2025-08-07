using MediatR;

namespace ClassifiedAds.API.Features.ClassifiedAds.CheckMetadata;

public class CheckMetadataRequest : IRequest
{
    public Guid CategoryId { get; set; }
    public List<CheckMetadataDynamicFormDetail> Details { get; set; }
    public MetadataControlType FormType { get; set; } = MetadataControlType.All;
}

public class CheckMetadataDynamicFormDetail
{
    public Guid TypeId { get; set; }
    public string Value { get; set; }
}

public enum MetadataControlType
{
    All,
    Detail,
    AdditionalDetail,
    Other
}