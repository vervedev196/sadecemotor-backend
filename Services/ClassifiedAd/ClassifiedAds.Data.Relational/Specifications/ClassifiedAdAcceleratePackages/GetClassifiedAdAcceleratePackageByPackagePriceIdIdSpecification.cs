using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAdAcceleratePackages;

public sealed class GetClassifiedAdAcceleratePackageByPackagePriceIdIdSpecification : BaseSpecification<ClassifiedAdAcceleratePackage>
{
    public GetClassifiedAdAcceleratePackageByPackagePriceIdIdSpecification(Guid classifiedAdId, Guid acceleratePackagePriceId, params string[] includes)
    {
        Criteria = ad => ad.ClassifiedAdId == classifiedAdId && ad.AcceleratePackagePriceId == acceleratePackagePriceId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}