using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MotorcycleMetadataTypeValues;

public sealed class CheckMotorcycleMetadataTypeValuesSpecification : BaseSpecification<MotorcycleMetadataTypeValue>
{
    public CheckMotorcycleMetadataTypeValuesSpecification(Guid motorcycleId, Guid metadataTypeId, params string[] includes)
    {
        Criteria = m =>
            m.MetadataTypeId == metadataTypeId &&
            m.MotorcycleId == motorcycleId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}