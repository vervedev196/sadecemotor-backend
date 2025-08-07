using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MotorcycleMetadataTypeValues;

public sealed class GetMotorcycleMetadataTypeValuesByIdSpecification : BaseSpecification<MotorcycleMetadataTypeValue>
{
    public GetMotorcycleMetadataTypeValuesByIdSpecification(Guid motorcycleMetadataTypeValueId, params string[] includes)
    {
        Criteria = m => 
            m.MotorcycleMetadataTypeValueId == motorcycleMetadataTypeValueId &&
            m.DeletedUtc == null;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}