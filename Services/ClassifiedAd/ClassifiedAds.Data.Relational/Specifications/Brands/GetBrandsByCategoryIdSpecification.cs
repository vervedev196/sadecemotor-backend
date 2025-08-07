using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Brands;

public sealed class GetBrandsByCategoryIdSpecification : BaseSpecification<Brand>
{
    public GetBrandsByCategoryIdSpecification(Guid categoryId, params string[] includes)
    {
        Criteria = brand => brand.CategoryId == categoryId;
        
        ApplyOrderBy(brand => brand.Name);
        ApplyNoTrack(true);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    
}