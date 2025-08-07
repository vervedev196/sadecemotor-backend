using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MetadataTypes;

public class GetMetadataTypeByGroupIdSpecifitacion : BaseSpecification<MetadataType>
{
    public GetMetadataTypeByGroupIdSpecifitacion(Guid metadataTypeGroupId, params string[] includes)
    {
        Criteria = type => type.MetadataTypeGroupId == metadataTypeGroupId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}