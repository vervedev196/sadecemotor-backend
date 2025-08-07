using Identity.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.BusinessAccounts;

public sealed class GetBusinessAccountByAccountIdSpecification : BaseSpecification<BusinessAccount>
{
    public GetBusinessAccountByAccountIdSpecification(Guid accountId, params string[] includes)
    {
        Criteria = account => account.AccountId == accountId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}