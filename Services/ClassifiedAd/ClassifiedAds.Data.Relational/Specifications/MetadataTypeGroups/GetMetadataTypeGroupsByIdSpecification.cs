using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MetadataTypeGroups;

public sealed class GetMetadataTypeGroupsByIdSpecification : BaseSpecification<MetadataTypeGroup>
{
    public GetMetadataTypeGroupsByIdSpecification(Guid metadataTypeGroupId, params string[] includes)
    {
        Criteria = metadataTypeGroup => metadataTypeGroup.MetadataTypeGroupId == metadataTypeGroupId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}