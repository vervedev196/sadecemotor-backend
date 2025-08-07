using Identity.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.AccountCommunicationPermissions;

public sealed class GetAccountCommunicationPermissionSpecification : BaseSpecification<AccountCommunicationPermission>
{
    public GetAccountCommunicationPermissionSpecification(params string[] includes)
    {
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}