using ClassifiedAds.Data.Relational.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MotorcycleComparisons;

public sealed class GetAllComparisonSpecification : BaseSpecification<MotorcycleComparison>
{
    public GetAllComparisonSpecification(int page, int pageSize, params string[] includes)
    {
        Criteria = PredicateBuilder.New<MotorcycleComparison>(true);

        ApplyOrderByDescending(o => o.CreatedUtc);
        ApplyPaging(page, pageSize);
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}