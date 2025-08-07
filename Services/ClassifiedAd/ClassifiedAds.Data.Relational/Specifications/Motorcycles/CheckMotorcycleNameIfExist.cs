using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Motorcycles;

public class CheckMotorcycleNameIfExist : BaseSpecification<Motorcycle>
{
    public CheckMotorcycleNameIfExist(Guid motorcycleId, string name, params string[] includes)
    {
        Criteria = motorcycle =>
            motorcycle.MotorcycleId != motorcycleId &&
            motorcycle.Name == name &&
            motorcycle.DeletedBy == null;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }

    public CheckMotorcycleNameIfExist(string name, params string[] includes)
    {
        Criteria = motorcycle =>
            motorcycle.Name == name;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}