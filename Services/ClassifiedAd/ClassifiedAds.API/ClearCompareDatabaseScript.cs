using ClassifiedAds.Data.Relational;
using ClassifiedAds.Data.Relational.Entities;
using LinqKit;
using Microsoft.EntityFrameworkCore;

namespace ClassifiedAds.API;

public class ClearCompareDatabaseScript(IServiceScopeFactory serviceCollection) : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var scope = serviceCollection.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        var compareList = context.MotorcycleComparisons.Include(i => i.MotorcycleComparisonRatings).ToList();

        var comparisons = new List<List<MotorcycleComparison>>();

        foreach (var compare in compareList)
        {
            var c = comparisons.Where(f => f.Any(w => (w.MotorcycleOneId == compare.MotorcycleOneId && w.MotorcycleTwoId == compare.MotorcycleTwoId)
                                                      || (w.MotorcycleTwoId == compare.MotorcycleOneId && w.MotorcycleOneId == compare.MotorcycleTwoId))).FirstOrDefault();

            if (c != null) c.Add(compare);
            else comparisons.Add(new List<MotorcycleComparison> { compare });
        }

        foreach (var c in comparisons.Where(w => w.Count > 1))
        {
            var c1 = c.FirstOrDefault();
            foreach (var c2 in c.Skip(1))
            {
                if (c2.MotorcycleComparisonRatings.Count > 0)
                {
                    c2.MotorcycleComparisonRatings.ForEach(f => f.SetComparisonId(c1.MotorcycleComparisonId));
                    context.MotorcycleComparisonRatings.UpdateRange(c2.MotorcycleComparisonRatings);
                }

                context.MotorcycleComparisons.Remove(c2);
                context.SaveChanges();
            }
        }

        Console.WriteLine($"Total {comparisons.Count} comparison found.");

        var newCompareList = context.MotorcycleComparisons.ToList();

        foreach (var c in newCompareList)
        {
            c.SetMotorcycleIds(c.MotorcycleOneId, c.MotorcycleTwoId);
            context.MotorcycleComparisons.Update(c);
            context.SaveChanges();
        }

        return Task.CompletedTask;
    }
}