using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.VehicleTypes;

public sealed class GetVehicleTypeByNameSpecification : BaseSpecification<VehicleType>
{
    public GetVehicleTypeByNameSpecification(string name, params string[] includes)
    {
        Criteria = type => type.Name == name;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}