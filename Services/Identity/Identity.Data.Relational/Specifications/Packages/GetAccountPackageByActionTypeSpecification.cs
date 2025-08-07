using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.Packages;

public class GetPackagesByTypeSpecification : BaseSpecification<Package>
{
    public GetPackagesByTypeSpecification(PackageType packageType,
        params string[] includes)
    {
        Criteria = c => c.PackageType == packageType;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}
