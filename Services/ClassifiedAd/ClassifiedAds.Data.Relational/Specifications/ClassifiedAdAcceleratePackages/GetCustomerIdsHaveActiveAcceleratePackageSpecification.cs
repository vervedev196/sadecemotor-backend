using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAdAcceleratePackages;

public sealed class GetCustomerIdsHaveActiveAcceleratePackageSpecification : BaseSpecification<ClassifiedAdAcceleratePackage>
{
    public GetCustomerIdsHaveActiveAcceleratePackageSpecification(params string[] includes)
    {
        Criteria = caap => caap.Status != ClassifiedAdAcceleratePackageStatus.PendingPayment;

        ApplyNoTrack(true);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}