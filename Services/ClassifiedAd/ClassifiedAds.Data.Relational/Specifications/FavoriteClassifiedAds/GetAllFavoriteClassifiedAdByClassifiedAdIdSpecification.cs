using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.FavoriteClassifiedAds;

public class GetAllFavoriteClassifiedAdByClassifiedAdIdSpecification : BaseSpecification<FavoriteClassifiedAd>
{
    public GetAllFavoriteClassifiedAdByClassifiedAdIdSpecification(Guid classifiedAdId, params string[] includes)
    {
        Criteria = fav => fav.ClassifiedAdId == classifiedAdId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}