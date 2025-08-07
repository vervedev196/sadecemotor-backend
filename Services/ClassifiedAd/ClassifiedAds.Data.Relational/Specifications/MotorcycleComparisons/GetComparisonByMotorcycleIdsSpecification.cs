using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MotorcycleComparisons;

public sealed class GetComparisonByMotorcycleIdsSpecification : BaseSpecification<MotorcycleComparison>
{
    public GetComparisonByMotorcycleIdsSpecification(Guid motorcycleOneId, Guid motorcycleTwoId, params string[] includes)
    {
        Criteria = comp => (comp.MotorcycleOneId == motorcycleOneId && comp.MotorcycleTwoId == motorcycleTwoId) ||
                           (comp.MotorcycleOneId == motorcycleTwoId && comp.MotorcycleTwoId == motorcycleOneId);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}