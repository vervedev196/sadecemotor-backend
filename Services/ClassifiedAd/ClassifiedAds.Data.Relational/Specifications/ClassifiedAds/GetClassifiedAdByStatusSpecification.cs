using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;

public sealed class GetClassifiedAdByStatusSpecification : BaseSpecification<ClassifiedAd>
{
    public GetClassifiedAdByStatusSpecification(Guid classifiedAdId, ClassifiedAdStatusType statusType, params string[] includes)
    {
        Criteria = x => x.ClassifiedAdId == classifiedAdId && x.Status == statusType;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}