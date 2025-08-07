using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.Data.Relational.Interfaces;

public interface IFavoriteClassifiedAdRepository : IGenericRepository<FavoriteClassifiedAd>
{
    Dictionary<Guid, int> GetFavoriteClassifiedAdCounts(List<Guid> classifiedAdIds);
}