using Identity.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.Accounts;

public class GetEidsStatusSpecification : BaseSpecification<AccountEids>
{
    public GetEidsStatusSpecification(Guid accountId, params string[] includes)
    {
        Criteria = e => e.AccountId == accountId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}