using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.FavoriteClassifiedAds;

public sealed class GetFavoriteClassifiedAdByIdSpecification : BaseSpecification<FavoriteClassifiedAd>
{
    public GetFavoriteClassifiedAdByIdSpecification(Guid accountId, Guid classifiedAdId)
    {
        Criteria = fav => fav.ClassifiedAdId == classifiedAdId && fav.FavoriteClassifiedAdList.AccountId == accountId;
    }
}