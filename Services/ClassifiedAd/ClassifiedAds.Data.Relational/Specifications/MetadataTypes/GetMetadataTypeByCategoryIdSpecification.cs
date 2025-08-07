using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MetadataTypes;

public class GetMetadataTypeByCategoryIdSpecification: BaseSpecification<MetadataType>
{
    public GetMetadataTypeByCategoryIdSpecification(Guid categoryId, params string[] includes)
    {
        Criteria = type => type.CategoryId == categoryId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}