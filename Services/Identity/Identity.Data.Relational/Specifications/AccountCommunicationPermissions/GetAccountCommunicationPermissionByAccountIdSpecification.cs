using Identity.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.AccountCommunicationPermissions;

public sealed class GetAccountCommunicationPermissionByAccountIdSpecification : BaseSpecification<AccountCommunicationPermission>
{
    public GetAccountCommunicationPermissionByAccountIdSpecification(Guid accountId, params string[] includes)
    {
        Criteria = permission => permission.AccountId == accountId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}