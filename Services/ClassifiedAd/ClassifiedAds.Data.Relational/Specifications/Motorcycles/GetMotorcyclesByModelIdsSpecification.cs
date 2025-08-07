using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Motorcycles;

public sealed class GetMotorcyclesByModelIdsSpecification : BaseSpecification<Motorcycle>
{
    public GetMotorcyclesByModelIdsSpecification(List<Guid> motorcycleModelIds, params string[] includes)
    {
        Criteria = m => motorcycleModelIds.Contains(m.BrandModelId);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}