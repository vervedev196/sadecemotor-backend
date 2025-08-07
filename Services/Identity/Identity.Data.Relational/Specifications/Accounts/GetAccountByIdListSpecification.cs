using Identity.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.Accounts;

public sealed class GetAccountByIdListSpecification : BaseSpecification<Account>
{
    public GetAccountByIdListSpecification(List<Guid> accountIds, params string[] includes)
    {
        Criteria = account => accountIds.Contains(account.Id);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}