using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.FavoriteClassifiedAds;

public sealed class GetFavoriteClassifiedAdByListIdSpecification : BaseSpecification<FavoriteClassifiedAd>
{
    public GetFavoriteClassifiedAdByListIdSpecification(Guid listId)
    {
        Criteria = fav => fav.FavoriteClassifiedAdListId == listId;
    }
}