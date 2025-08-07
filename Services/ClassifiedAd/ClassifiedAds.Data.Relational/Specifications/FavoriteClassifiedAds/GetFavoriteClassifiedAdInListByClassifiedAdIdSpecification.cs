using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.FavoriteClassifiedAds;

public sealed class GetFavoriteClassifiedAdInListByClassifiedAdIdSpecification : BaseSpecification<FavoriteClassifiedAd>
{
    public GetFavoriteClassifiedAdInListByClassifiedAdIdSpecification(Guid listId, Guid classifiedAdId, params string[] includes)
    {
        Criteria = fav => fav.FavoriteClassifiedAdListId == listId && fav.ClassifiedAdId == classifiedAdId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}