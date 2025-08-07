using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.AcceleratePackagePrices;

public sealed class GetAcceleratePackagePriceByIdSpecification : BaseSpecification<AcceleratePackagePrice>
{
    public GetAcceleratePackagePriceByIdSpecification(Guid acceleratePriceId, params string[] includes)
    {
        Criteria = ad => ad.AcceleratePackagePriceId == acceleratePriceId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}