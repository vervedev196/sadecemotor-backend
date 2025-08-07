using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAdAcceleratePackages;

public class GetClassifiedAdAcceleratePackagesByCustomerIdSpecification : BaseSpecification<ClassifiedAdAcceleratePackage>
{
    public GetClassifiedAdAcceleratePackagesByCustomerIdSpecification(Guid customerId, int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = ad => ad.ClassifiedAd.CustomerId == customerId;

        ApplyNoTrack(true);
        ApplyOrderByDescending(ad => ad.CreatedUtc);
        ApplyPaging(pageIndex, pageSize);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}