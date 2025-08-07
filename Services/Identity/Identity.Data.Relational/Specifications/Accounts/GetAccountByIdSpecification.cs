using Identity.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.Accounts;

public sealed class GetAccountByIdSpecification : BaseSpecification<Account>
{
    public GetAccountByIdSpecification(Guid accountId, params string[] includes)
    {
        Criteria = account => account.Id == accountId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}