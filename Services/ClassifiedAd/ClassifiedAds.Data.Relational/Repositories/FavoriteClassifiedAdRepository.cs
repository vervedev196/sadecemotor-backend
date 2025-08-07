using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Repositories;

public class FavoriteClassifiedAdRepository(ApplicationDbContext dbContext)
    : GenericRepository<ApplicationDbContext, FavoriteClassifiedAd>(dbContext), IFavoriteClassifiedAdRepository
{
    public Dictionary<Guid, int> GetFavoriteClassifiedAdCounts(List<Guid> classifiedAdIds)
    {
        var result = dbContext.FavoriteClassifiedAds.Where(w => classifiedAdIds.Contains(w.ClassifiedAdId))
            .GroupBy(x => x.ClassifiedAdId).ToDictionary(x => x.Key, x => x.Count());

        return result;
    }
}