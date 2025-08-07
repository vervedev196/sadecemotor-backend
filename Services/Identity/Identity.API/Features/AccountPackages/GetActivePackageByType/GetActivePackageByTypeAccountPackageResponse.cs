using Identity.Data.Relational.Enums;

namespace Identity.API.Features.AccountPackages.GetActivePackageByType;

public class GetActivePackageByTypeResponse
{
    public Guid Id { get; set; }
    public PackageType Type { get; set; }
    public string Name { get; set; }
    public int RemainingDay { get; set; }
    public DateTime StartDate { get; set; }
}