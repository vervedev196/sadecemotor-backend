using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MotorcycleComparisonRatings;

public sealed class GetComparisonRatingByAccountSpecification : BaseSpecification<MotorcycleComparisonRating>
{
    public GetComparisonRatingByAccountSpecification(Guid motorcycleComparisonId, Guid accountId, params string[] includes)
    {
        Criteria = comp => comp.MotorcycleComparisonId == motorcycleComparisonId && comp.AccountId == accountId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}