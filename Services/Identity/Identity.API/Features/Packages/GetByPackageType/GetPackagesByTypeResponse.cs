using Identity.Data.Relational.ValueObjects;
using Identity.Data.Relational.Enums;

namespace Identity.API.Features.Packages.GetByPackageType;

public class GetPackagesByTypeResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string MainFeatureName { get; set; }
    public int MainFeatureQuota { get; set; }
    public PackageFeatureType MainFeatureType { get; set; }
    public PackageType Type { get; set; }
    public List<string> Features { get; set; }
    public Money Price { get; set; } //Will set only monthly ...
    public List<PackagePeriod> Period { get; set; }
}