using Identity.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.AccountCommunicationPermissions;

public sealed class GetAllWaitingAccountsCommunicationPermissionSpecification : BaseSpecification<AccountCommunicationPermission>
{
    public GetAllWaitingAccountsCommunicationPermissionSpecification(params string[] includes)
    {
        Criteria = account => !account.Completed;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}