using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.Packages;

public class GetPackageSpecification : BaseSpecification<Package>
{
    public GetPackageSpecification(Guid packageId,
        params string[] includes)
    {
        Criteria = c => c.PackageId == packageId;

        foreach (var include in includes)
        {
            AddInclude(include);
            // deneme
        }
    }
    
    public GetPackageSpecification(PackageType packageType, bool isDefault,
        params string[] includes)
    {
        Criteria = c => c.PackageType == packageType && c.IsDefaultForAll == true;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}
