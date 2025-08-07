using Identity.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.AccountEidses;

public sealed class GetAccountEidsByAccountIdSpecification : BaseSpecification<AccountEids>
{
    public GetAccountEidsByAccountIdSpecification(Guid accountId, params string[] includes)
    {
        Criteria = eids => eids.AccountId == accountId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}