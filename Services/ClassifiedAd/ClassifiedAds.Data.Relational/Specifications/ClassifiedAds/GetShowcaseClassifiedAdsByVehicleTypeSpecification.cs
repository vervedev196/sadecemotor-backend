using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;

public sealed class GetShowcaseClassifiedAdsByVehicleTypeSpecification : BaseSpecification<ClassifiedAd>
{
    public GetShowcaseClassifiedAdsByVehicleTypeSpecification(Guid? vehicleTypeId, List<Guid> showInListMetadataTypeIds,
        params string[] includes)
    {
        Criteria = ad => ad.Status == ClassifiedAdStatusType.Active && ad.AdAcceleratePackages.Any(a => a.AcceleratePlace == AcceleratePlace.Showcase);
        
        if (vehicleTypeId != null)
        {
            Criteria = Criteria.And(ad => ad.BrandModel.VehicleTypeId == vehicleTypeId);
        }

        ApplyOrderByDescending(o => o.CreatedUtc);
        ApplyPaging(0, 15);
        AddInclude(i => i.Metadata.Where(w => showInListMetadataTypeIds.Contains(w.MetadataTypeId.Value)));
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}