using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.AcceleratePackagePrices;

public sealed class GetAllAcceleratePackagePricesByCategoryIdSpecification : BaseSpecification<AcceleratePackagePrice>
{
    public GetAllAcceleratePackagePricesByCategoryIdSpecification(Guid categoryId, params string[] includes)
    {
        Criteria = ad => ad.CategoryId == categoryId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}