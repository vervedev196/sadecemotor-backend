using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MetadataValues;

public sealed class GetMetadataValueByIdSpecification : BaseSpecification<MetadataValue>
{
    public GetMetadataValueByIdSpecification(Guid? metadataValueId, params string[] includes)
    {
        Criteria = metadataValue => metadataValue.MetadataValueId == metadataValueId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    
    public GetMetadataValueByIdSpecification(Guid? metadataValueId, Guid metadataTypeId, params string[] includes)
    {
        Criteria = metadataValue => metadataValue.MetadataValueId == metadataValueId &&
                                    metadataValue.MetadataTypeId == metadataTypeId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}