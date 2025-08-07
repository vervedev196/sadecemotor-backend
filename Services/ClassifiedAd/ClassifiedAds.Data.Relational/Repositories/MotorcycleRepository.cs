using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Repositories;

public class MotorcycleRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, Motorcycle>(dbContext), IMotorcycleRepository
{
    public async Task<List<Brand>> GetMotorcycleBrands()
    {
        var brandIds = await dbContext.Motorcycles.AsNoTracking().Select(s => s.BrandId).Distinct().ToListAsync();
        var response = await dbContext.Brands.Where(w => brandIds.Contains(w.BrandId)).AsNoTracking().OrderBy(o => o.Name).ToListAsync();
        return response;
    }

    public async Task<List<BrandModel>> GetMotorcycleBrandModels(Guid brandId)
    {
        var brandModelIds = await dbContext.Motorcycles.Where(w => w.BrandId == brandId).AsNoTracking().Select(s => s.BrandModelId).Distinct().ToListAsync();
        var response = await dbContext.BrandModels.Where(w => brandModelIds.Contains(w.BrandModelId)).AsNoTracking().OrderBy(o => o.Name).ToListAsync();
        return response;
    }
}