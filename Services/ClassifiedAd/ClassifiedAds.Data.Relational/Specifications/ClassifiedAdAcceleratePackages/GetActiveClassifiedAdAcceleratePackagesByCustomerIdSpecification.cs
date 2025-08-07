using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAdAcceleratePackages;

public class GetActiveClassifiedAdAcceleratePackagesByCustomerIdSpecification : BaseSpecification<ClassifiedAdAcceleratePackage>
{
    public GetActiveClassifiedAdAcceleratePackagesByCustomerIdSpecification(Guid customerId, params string[] includes)
    {
        Criteria = ad => ad.ClassifiedAd.CustomerId == customerId
                         && ad.Status == ClassifiedAdAcceleratePackageStatus.Active
                         && ad.EndDate >= DateTime.UtcNow;

        ApplyNoTrack(true);
        ApplyOrderByDescending(ad => ad.EndDate);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}