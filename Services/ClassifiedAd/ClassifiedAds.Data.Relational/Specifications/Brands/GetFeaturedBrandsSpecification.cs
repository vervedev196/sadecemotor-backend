using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Brands;

public sealed class GetFeaturedBrandsSpecification : BaseSpecification<Brand>
{
    public GetFeaturedBrandsSpecification(Guid categoryId, params string[] includes)
    {
        Criteria = brand => brand.FeaturedOrder.HasValue
                            && brand.CategoryId == categoryId;

        ApplyOrderBy(brand => brand.FeaturedOrder);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}