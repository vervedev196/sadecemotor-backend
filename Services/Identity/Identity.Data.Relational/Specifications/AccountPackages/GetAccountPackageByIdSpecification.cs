using Identity.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.AccountPackages;

public class GetAccountPackageByAccountIdSpecification : BaseSpecification<AccountPackage>
{
    public GetAccountPackageByAccountIdSpecification(Guid accountId, Guid accountPackageId, params string[] includes)
    {
        Criteria = c => c.AccountId == accountId && c.AccountPackageId == accountPackageId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    public GetAccountPackageByAccountIdSpecification(Guid accountId, params string[] includes)
    {
        Criteria = c => c.AccountId == accountId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}

public class GetAccountPackageByIdSpecification : BaseSpecification<AccountPackage>
{
    public GetAccountPackageByIdSpecification(Guid accountPackageId, params string[] includes)
    {
        Criteria = c => c.AccountPackageId == accountPackageId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}