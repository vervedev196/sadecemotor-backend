using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MetadataTypeGroups;

public sealed class GetMetadataTypeGroupsByNameSpecification : BaseSpecification<MetadataTypeGroup>
{
    public GetMetadataTypeGroupsByNameSpecification(string name, params string[] includes)
    {
        Criteria = type => type.Name == name;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}