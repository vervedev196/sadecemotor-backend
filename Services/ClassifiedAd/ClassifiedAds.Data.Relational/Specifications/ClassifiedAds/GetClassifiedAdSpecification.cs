using ClassifiedAds.Data.Relational.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;

public sealed class GetClassifiedAdSpecification : BaseSpecification<ClassifiedAd>
{
    public GetClassifiedAdSpecification(params string[] includes)
    {
        Criteria = PredicateBuilder.New<ClassifiedAd>(true);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}