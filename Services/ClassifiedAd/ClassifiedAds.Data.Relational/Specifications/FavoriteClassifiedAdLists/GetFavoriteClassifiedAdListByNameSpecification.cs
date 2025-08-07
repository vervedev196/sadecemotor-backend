using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.FavoriteClassifiedAdLists;

public sealed class GetFavoriteClassifiedAdListByNameSpecification : BaseSpecification<FavoriteClassifiedAdList>
{
    public GetFavoriteClassifiedAdListByNameSpecification(Guid accountId, string listName)
    {
        Criteria = list => list.Name == listName && list.AccountId == accountId;
    }
    public GetFavoriteClassifiedAdListByNameSpecification(Guid accountId, Guid listId)
    {
        Criteria = list => list.AccountId == accountId && list.FavoriteClassifiedAdListId == listId;
    }
}