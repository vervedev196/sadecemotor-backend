using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.VehicleTypes;

public sealed class GetVehicleTypeByIdSpecification : BaseSpecification<VehicleType>
{
    public GetVehicleTypeByIdSpecification(Guid vehicleTypeId, params string[] includes)
    {
        Criteria = type => type.VehicleTypeId == vehicleTypeId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    public GetVehicleTypeByIdSpecification(List<Guid> vehicleTypeIds, params string[] includes)
    {
        Criteria = type => vehicleTypeIds.Contains(type.VehicleTypeId);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}