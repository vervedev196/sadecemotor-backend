using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Motorcycles;

public class CheckMotorcycleIfExistSpecification : BaseSpecification<Motorcycle>
{
    public CheckMotorcycleIfExistSpecification(Guid branId, Guid brandModelId, params string[] includes)
    {
        Criteria = motorcycle =>
            motorcycle.BrandId == branId &&
            motorcycle.BrandModelId == brandModelId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}