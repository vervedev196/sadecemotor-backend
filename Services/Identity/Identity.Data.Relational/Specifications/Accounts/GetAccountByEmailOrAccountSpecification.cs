using Identity.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.Accounts;

public class GetAccountByEmailOrAccountSpecification : BaseSpecification<Account>
{
    public GetAccountByEmailOrAccountSpecification(string? accountSearch, params string[] includes)
    {
        if (!string.IsNullOrEmpty(accountSearch))
            Criteria = account => account.Email == accountSearch ||
                                  account.UserName == accountSearch;
        foreach (var include in includes) AddInclude(include);
    }
}