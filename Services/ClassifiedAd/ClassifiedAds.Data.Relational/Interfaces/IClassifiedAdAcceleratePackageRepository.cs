using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.Data.Relational.Interfaces;

public interface IClassifiedAdAcceleratePackageRepository : IGenericRepository<ClassifiedAdAcceleratePackage>
{
    public List<ActivePassiveAcceleratePackageGroupByDate> GetAcceleratePackagesGroupByDate(DateGroupType dateGroupType, DateTime? startDate, DateTime? endDate);
}