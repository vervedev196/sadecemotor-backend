using ClassifiedAds.Data.Relational.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.VehicleTypes;

public sealed class GetAllVehicleSpecification : BaseSpecification<VehicleType>
{
    public GetAllVehicleSpecification(params string[] includes)
    {
        Criteria = PredicateBuilder.New<VehicleType>(true);

        ApplyNoTrack(true);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}