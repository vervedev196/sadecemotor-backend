using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.BrandPools;

public sealed class GetBrandPoolByIdSpecification : BaseSpecification<BrandPool>
{
    public GetBrandPoolByIdSpecification(Guid brandPoolId, params string[] includes)
    {
        Criteria = brandPool => brandPool.BrandPoolId == brandPoolId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}