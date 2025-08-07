using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAdAcceleratePackages;

public class GetAllClassifiedAdAcceleratePackagesByCustomerIdSpecification : BaseSpecification<ClassifiedAdAcceleratePackage>
{
    public GetAllClassifiedAdAcceleratePackagesByCustomerIdSpecification(Guid customerId, params string[] includes)
    {
        Criteria = ad => ad.ClassifiedAd.CustomerId == customerId;

        ApplyNoTrack(true);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}