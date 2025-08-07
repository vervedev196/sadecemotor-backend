using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.FavoriteClassifiedAdLists;

public sealed class GetAllFavoriteClassifiedAdListsSpecification : BaseSpecification<FavoriteClassifiedAdList>
{
    public GetAllFavoriteClassifiedAdListsSpecification(Guid accountId, params string[] includes)
    {
        Criteria = fav => fav.AccountId == accountId;
        
        //AddInclude(i => i.FavoriteClassifiedAds.Any .FirstOrDefault().ClassifiedAd.Media.FirstOrDefault(f => f.IsCover));
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}