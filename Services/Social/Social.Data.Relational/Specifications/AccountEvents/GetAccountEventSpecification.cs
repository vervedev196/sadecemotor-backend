using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.AccountEvents;

public sealed class GetAccountEventSpecification : BaseSpecification<AccountEvent>
{
    public GetAccountEventSpecification(Guid eventId, Guid accountId, params string[] includes)
    {
        Criteria = accountEvent => accountEvent.EventId == eventId &&
                                   accountEvent.AccountId == accountId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}