using ClassifiedAds.Data.Relational.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.AcceleratePackagePrices;

public class GetAllAcceleratePackagePricesSpecification: BaseSpecification<AcceleratePackagePrice>
{
    public GetAllAcceleratePackagePricesSpecification(params string[] includes)
    {
        Criteria = PredicateBuilder.New<AcceleratePackagePrice>(true);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}