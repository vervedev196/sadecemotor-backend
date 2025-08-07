using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MetadataValues;

public sealed class GetMetadataValueByMetadataTypeIdSpecification : BaseSpecification<MetadataValue>
{
    public GetMetadataValueByMetadataTypeIdSpecification(Guid metadataTypeId, params string[] includes)
    {
        Criteria = metadataValue => metadataValue.MetadataTypeId == metadataTypeId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}