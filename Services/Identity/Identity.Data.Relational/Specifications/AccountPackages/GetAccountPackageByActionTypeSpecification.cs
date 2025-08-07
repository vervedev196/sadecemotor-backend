using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.AccountPackages;

public class GetAccountPackageByFeatureTypeSpecification : BaseSpecification<AccountPackage>
{
    public GetAccountPackageByFeatureTypeSpecification(Guid accountId, params string[] includes)
    {
        Criteria = c =>
            c.AccountId == accountId &&
            c.EndDate > DateTime.UtcNow &&
            c.Status == AccountPackageStatus.Active && c.StartDate < DateTime.UtcNow;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}