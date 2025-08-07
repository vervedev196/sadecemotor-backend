using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MotorcycleMetadata;

public sealed class GetMotorcycleMetadataByValueIdSpecification : BaseSpecification<MotorcycleMetadataTypeValue>
{
    public GetMotorcycleMetadataByValueIdSpecification(Guid metadataValueId, params string[] includes)
    {
        Criteria = m => m.MetadataValueId == metadataValueId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}