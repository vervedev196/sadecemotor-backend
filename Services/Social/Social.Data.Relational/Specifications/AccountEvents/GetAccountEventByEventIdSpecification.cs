using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.AccountEvents;

public sealed class GetAccountEventByEventIdSpecification : BaseSpecification<AccountEvent>
{
    public GetAccountEventByEventIdSpecification(Guid accountId, params string[] includes)
    {
        Criteria = accountEvent => accountEvent.AccountId == accountId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}