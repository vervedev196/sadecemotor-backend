using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.AccountPackages;

public sealed class GetAccountPackageByPackageTypeSpecification : BaseSpecification<AccountPackage>
{
    public GetAccountPackageByPackageTypeSpecification(Guid accountId, PackageType packageType,
        params string[] includes)
    {
        Criteria = c =>
            c.AccountId == accountId && c.Package.PackageType == packageType &&
            c.Status == AccountPackageStatus.Active &&
            c.EndDate >= DateTime.UtcNow;
        
        ApplyOrderBy(o => o.EndDate);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}