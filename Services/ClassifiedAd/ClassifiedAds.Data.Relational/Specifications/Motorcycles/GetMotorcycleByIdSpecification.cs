using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Motorcycles;

public class GetMotorcycleByIdSpecification : BaseSpecification<Motorcycle>
{
    public GetMotorcycleByIdSpecification(Guid motorcycleId, params string[] includes)
    {
        Criteria = motorcycle => motorcycle.MotorcycleId == motorcycleId &&
                                 motorcycle.DeletedUtc == null;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}