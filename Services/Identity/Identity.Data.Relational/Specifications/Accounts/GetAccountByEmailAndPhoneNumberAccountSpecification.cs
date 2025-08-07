using Identity.Data.Relational.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.Accounts;

public class GetAccountByEmailAndPhoneNumberAccountSpecification : BaseSpecification<Account>
{
    public GetAccountByEmailAndPhoneNumberAccountSpecification(string email,string phone,bool? isActivated = null, params string[] includes)
    {
        Criteria = account => (account.Email == email ||
                               account.PhoneNumber == phone);
        if (isActivated != null)
        {
            Criteria = Criteria.And(account => account.IsActivated == isActivated);
        }
        
        ApplyOrderByDescending(account => account.CreatedUtc);
        
        foreach (var include in includes) 
            AddInclude(include);
    }
}