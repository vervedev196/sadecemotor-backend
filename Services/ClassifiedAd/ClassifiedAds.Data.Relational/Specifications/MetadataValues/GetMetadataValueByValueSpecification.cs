using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MetadataValues;

public sealed class GetMetadataValueByValueSpecification : BaseSpecification<MetadataValue>
{
    public GetMetadataValueByValueSpecification(Guid valueId, params string[] includes)
    {
        Criteria = metadataValue => metadataValue.MetadataValueId == valueId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}

public sealed class GetMetadataValueByValueAndTypeIdSpecification : BaseSpecification<MetadataValue>
{
    public GetMetadataValueByValueAndTypeIdSpecification(Guid typeId, string value, params string[] includes)
    {
        Criteria = metadataValue => metadataValue.Value == value && metadataValue.MetadataTypeId == typeId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }   
}