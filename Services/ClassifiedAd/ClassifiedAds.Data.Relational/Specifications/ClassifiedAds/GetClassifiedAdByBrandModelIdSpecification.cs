using SadeceMotor.Shared.EntityFramework.Abstractions;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;

public sealed class GetClassifiedAdByBrandModelIdSpecification : BaseSpecification<ClassifiedAd>
{
    public GetClassifiedAdByBrandModelIdSpecification(Guid brandModelId, params string[] includes)
    {
        Criteria = ad => ad.BrandModelId == brandModelId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}