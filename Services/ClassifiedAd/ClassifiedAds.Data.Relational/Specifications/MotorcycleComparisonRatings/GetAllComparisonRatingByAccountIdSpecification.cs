using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MotorcycleComparisonRatings;

public sealed class GetAllComparisonRatingByAccountIdSpecification : BaseSpecification<MotorcycleComparisonRating>
{
    public GetAllComparisonRatingByAccountIdSpecification(Guid accountId, params string[] includes)
    {
        Criteria = comp => comp.AccountId == accountId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}