using Identity.Data.Relational.Enums;

namespace Identity.API.Features.AccountPackages.Check;

public class CheckAccountPackageResponse
{
    public Guid? Id { get; set; }
    public string? Name { get; set; }
    public PackageType? Type { get; set; }
    public PackageFeatureType? FeatureType { get; set; }
    public List<string>? ActionTypeKeys { get; set; }
    public int AvailableQuota { get; set; }
    public int TotalQuota { get; set; }
}