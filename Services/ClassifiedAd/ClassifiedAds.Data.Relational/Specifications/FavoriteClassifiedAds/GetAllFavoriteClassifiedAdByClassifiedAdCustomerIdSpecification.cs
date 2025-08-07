using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.FavoriteClassifiedAds;

public sealed class GetAllFavoriteClassifiedAdByClassifiedAdCustomerIdSpecification : BaseSpecification<FavoriteClassifiedAd>
{
    public GetAllFavoriteClassifiedAdByClassifiedAdCustomerIdSpecification(Guid accountId, params string[] includes)
    {
        Criteria = fav => fav.ClassifiedAd.CustomerId == accountId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}