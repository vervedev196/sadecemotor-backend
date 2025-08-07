using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MotorcycleMetadataTypeValues;

public sealed class CheckMotorcycleMetadataTypeValuesIfExistSpecification : BaseSpecification<MotorcycleMetadataTypeValue>
{
    public CheckMotorcycleMetadataTypeValuesIfExistSpecification(Guid motorcycleMetadataTypeValueId, Guid motorcycleId, Guid metadataTypeId, Guid? metadataValueId, params string[] includes)
    {
        Criteria = m => 
            m.MotorcycleMetadataTypeValueId != motorcycleMetadataTypeValueId &&
            m.MotorcycleId == motorcycleId &&
            m.MetadataTypeId == metadataTypeId &&
            m.MetadataValueId == metadataValueId &&
            m.DeletedUtc == null;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}