using Identity.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.Accounts;

public sealed class GetAccountByEmailSpecification : BaseSpecification<Account>
{
    public GetAccountByEmailSpecification(string email, params string[] includes)
    {
        Criteria = account => account.Email == email;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}