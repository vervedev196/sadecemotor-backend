using Identity.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.Accounts;

public sealed class GetAccountByPhoneNumberSpecification : BaseSpecification<Account>
{
    public GetAccountByPhoneNumberSpecification(string phoneNumber, params string[] includes)
    {
        Criteria = account => account.PhoneNumber == phoneNumber;
        
        ApplyOrderByDescending(account => account.CreatedUtc);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}