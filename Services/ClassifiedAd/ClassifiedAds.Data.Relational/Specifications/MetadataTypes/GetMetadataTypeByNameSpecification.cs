using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MetadataTypes;

public sealed class GetMetadataTypeByNameSpecification : BaseSpecification<MetadataType>
{
    public GetMetadataTypeByNameSpecification(string name, params string[] includes)
    {
        Criteria = type => type.Name == name;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    public GetMetadataTypeByNameSpecification(string name, Guid categoryId, params string[] includes)
    {
        Criteria = type => type.Name == name && type.CategoryId == categoryId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}