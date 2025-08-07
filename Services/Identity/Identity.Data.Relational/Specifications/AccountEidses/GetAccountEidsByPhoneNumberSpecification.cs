using Identity.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.AccountEidses;

public sealed class GetAccountEidsByPhoneNumberSpecification : BaseSpecification<AccountEids>
{
    public GetAccountEidsByPhoneNumberSpecification(string phoneNumber, params string[] includes)
    {
        Criteria = eids => eids.PhoneNumer == phoneNumber;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}