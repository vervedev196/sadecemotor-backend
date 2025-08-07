using Notifications.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Enums;

namespace Notifications.Data.Relational.Specifications.Accounts;

public sealed class GetAccountsByIdsSpecification : BaseSpecification<Account>
{
    public GetAccountsByIdsSpecification(List<Guid> accountIds, params string[] includes)
    {
        Criteria = s => accountIds.Contains(s.AccountId);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    public GetAccountsByIdsSpecification(Guid accountId, params string[] includes)
    {
        Criteria = s => s.AccountId == accountId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}