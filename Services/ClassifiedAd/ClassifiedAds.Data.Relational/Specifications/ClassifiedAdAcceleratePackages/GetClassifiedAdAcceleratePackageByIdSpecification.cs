using ClassifiedAds.Data.Relational.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAdAcceleratePackages;

public sealed class GetClassifiedAdAcceleratePackageByIdSpecification : BaseSpecification<ClassifiedAdAcceleratePackage>
{
    public GetClassifiedAdAcceleratePackageByIdSpecification(Guid classifiedAdId, bool GetPendingPayment = false, params string[] includes)
    {
        Criteria = ad => ad.ClassifiedAdId == classifiedAdId;
        
        if (GetPendingPayment)
        {
            Criteria = Criteria.And(ad => ad.Status == Enums.ClassifiedAdAcceleratePackageStatus.PendingPayment);
        }
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}