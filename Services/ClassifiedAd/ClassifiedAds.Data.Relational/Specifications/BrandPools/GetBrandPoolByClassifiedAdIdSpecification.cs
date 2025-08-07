using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.BrandPools;

public sealed class GetBrandPoolByClassifiedAdIdSpecification : BaseSpecification<BrandPool>
{
    public GetBrandPoolByClassifiedAdIdSpecification(Guid classifiedAdId, params string[] includes)
    {
        Criteria = brandPool => brandPool.ClassifiedAdId == classifiedAdId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    public GetBrandPoolByClassifiedAdIdSpecification(Guid classifiedAdId, bool approved, params string[] includes)
    {
        Criteria = brandPool => brandPool.ClassifiedAdId == classifiedAdId && brandPool.ApprovedUtc.HasValue == approved;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}