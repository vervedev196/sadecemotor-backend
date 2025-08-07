using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.FavoriteClassifiedAds;

public sealed class GetFavoriteClassifiedAdByClassifiedAdIdSpecification : BaseSpecification<FavoriteClassifiedAd>
{
    public GetFavoriteClassifiedAdByClassifiedAdIdSpecification(Guid accountId, Guid classifiedAdId)
    {
        Criteria = fav => fav.ClassifiedAdId == classifiedAdId && fav.FavoriteClassifiedAdList.AccountId == accountId;
        
        Includes.Add(fav => fav.FavoriteClassifiedAdList);
    }
}