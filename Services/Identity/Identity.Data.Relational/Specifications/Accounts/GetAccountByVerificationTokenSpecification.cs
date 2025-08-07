using Identity.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.Accounts;

public sealed class GetAccountByVerificationTokenSpecification : BaseSpecification<Account>
{
    public GetAccountByVerificationTokenSpecification(string token)
    {
        Criteria = account => account.EmailConfirmationToken == token;
    }
}