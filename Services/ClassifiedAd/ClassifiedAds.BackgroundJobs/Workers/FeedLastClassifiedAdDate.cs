using ClassifiedAds.BackgroundJobs.Interfaces;
using ClassifiedAds.Data.Relational;
using ClassifiedAds.Data.Relational.Enums;
using Microsoft.EntityFrameworkCore;

namespace ClassifiedAds.BackgroundJobs.Workers;

public class FeedLastClassifiedAdDate(IServiceProvider serviceProvider) : IWorkerService
{
    ApplicationDbContext context;

    public async Task Execute()
    {
        using (var scope = serviceProvider.CreateScope())
        {
            context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            
            var classifiedAds = context.ClassifiedAds.Where(w => w.Status == ClassifiedAdStatusType.Active).ToList();

            var brandIds = classifiedAds.Select(s => s.BrandId).Distinct().ToList();
            var brands = context.Brands.Where(w => !brandIds.Contains(w.BrandId) && w.LastClassifiedAdDate == null).ToList();
            brands.ForEach(f => f.SetLastClassifiedAdDate(DateTime.UtcNow, "bulk"));
            await context.SaveChangesAsync();
            
            var brandModelIds = classifiedAds.Select(s => s.BrandModelId).Distinct().ToList();
            var brandModels = context.BrandModels.Where(w => !brandModelIds.Contains(w.BrandModelId) && w.LastClassifiedAdDate == null).ToList();
            brandModels.ForEach(f => f.SetLastClassifiedAdDate(DateTime.UtcNow, "bulk"));
            await context.SaveChangesAsync();
            
            var citiyIds = classifiedAds.Select(s => s.CityId).Distinct().ToList();
            var cities = context.Cities.Where(w => !citiyIds.Contains(w.CityId) && w.LastClassifiedAdDate == null).ToList();
            cities.ForEach(f => f.SetLastClassifiedAdDate(DateTime.UtcNow));
            await context.SaveChangesAsync();
            
            var townIds = classifiedAds.Select(s => s.TownId).Distinct().ToList();
            var towns = context.Towns.Where(w => !townIds.Contains(w.TownId) && w.LastClassifiedAdDate == null).ToList();
            towns.ForEach(f => f.SetLastClassifiedAdDate(DateTime.UtcNow));
            await context.SaveChangesAsync();
            
            var activeBrandModels = context.BrandModels.Where(w => brandModelIds.Contains(w.BrandModelId)).ToList();
            var vehicleIds = activeBrandModels.Select(s => s.VehicleTypeId).Distinct();
            var vehicles = context.VehicleTypes.Where(w => !vehicleIds.Contains(w.VehicleTypeId) && w.LastClassifiedAdDate == null).ToList();
            vehicles.ForEach(f => f.SetLastClassifiedAdDate(DateTime.UtcNow));
            await context.SaveChangesAsync();
        }
    }
}