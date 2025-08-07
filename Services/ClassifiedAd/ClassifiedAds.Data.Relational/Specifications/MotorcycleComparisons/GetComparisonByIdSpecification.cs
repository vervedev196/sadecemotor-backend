using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MotorcycleComparisons;

public sealed class GetComparisonByIdSpecification : BaseSpecification<MotorcycleComparison>
{
    public GetComparisonByIdSpecification(Guid motorcycleComparisonId, params string[] includes)
    {
        Criteria = comp => comp.MotorcycleComparisonId == motorcycleComparisonId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}