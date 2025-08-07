using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Enums;

namespace Identity.Data.Relational.Specifications.AccountAttributes;

public sealed class GetAccountAttributesByAccountIdSpecification : BaseSpecification<Entities.AccountAttributes>
{
    public GetAccountAttributesByAccountIdSpecification(Guid accountId, List<AccountAttributeScopes>? scopes = null, params string[] includes)
    {
        Criteria = attributes => attributes.AccountId == accountId;

        if (scopes != null)
        {
            Criteria.And(attributes => scopes.Contains(attributes.Scope));
        }
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}