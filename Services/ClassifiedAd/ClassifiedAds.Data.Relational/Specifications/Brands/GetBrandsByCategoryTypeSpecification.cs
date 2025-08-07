using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Brands;

public sealed class GetBrandsByCategoryTypeSpecification : BaseSpecification<Brand>
{
    public GetBrandsByCategoryTypeSpecification(CategoryType categoryType, params string[] includes)
    {
        Criteria = brand => brand.Category.CategoryType == categoryType;
        
        ApplyOrderBy(brand => brand.Name);
        ApplyNoTrack(true);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}