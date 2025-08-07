using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Metadatas;

public sealed class GetMetadataByValueIdSpecification : BaseSpecification<Metadata>
{
    public GetMetadataByValueIdSpecification(Guid metadataValueId, params string[] includes)
    {
        Criteria = metadata => metadata.MetadataValueId == metadataValueId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}