using Identity.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.Accounts
{
    public sealed class GetAccountsByEmailsSpecification : BaseSpecification<Account>
    {
        public GetAccountsByEmailsSpecification(List<string> emails, params string[] includes)
        {
            Criteria = account => !string.IsNullOrWhiteSpace(account.Email) && emails.Contains(account.Email);

            foreach (var include in includes)
            {
                AddInclude(include);
            }
        }
    }
}
