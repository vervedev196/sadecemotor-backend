using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.Data.Relational.Interfaces;

public interface IMotorcycleRepository : IGenericRepository<Motorcycle>
{
    Task<List<Brand>> GetMotorcycleBrands();
    Task<List<BrandModel>> GetMotorcycleBrandModels(Guid brandId);
}