using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.FavoriteClassifiedAdLists;

public sealed class GetFavoriteClassifiedAdListByIdSpecification : BaseSpecification<FavoriteClassifiedAdList>
{
    public GetFavoriteClassifiedAdListByIdSpecification(Guid listId)
    {
        Criteria = list => list.FavoriteClassifiedAdListId == listId;
    }    
    
    public GetFavoriteClassifiedAdListByIdSpecification(Guid accountId, Guid listId, params string[] includes)
    {
        Criteria = list => list.FavoriteClassifiedAdListId == listId && list.AccountId == accountId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}