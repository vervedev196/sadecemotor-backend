using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MetadataTypes;

public sealed class GetMetadataTypeConfigsByShowInListSpecification : BaseSpecification<MetadataTypeConfig>
{
    public GetMetadataTypeConfigsByShowInListSpecification(params string[] includes)
    {
        Criteria = config => config.ShowInList;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}