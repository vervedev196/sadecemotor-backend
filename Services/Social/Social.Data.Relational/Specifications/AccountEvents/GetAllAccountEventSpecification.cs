using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.AccountEvents;

public sealed class GetAllAccountEventSpecification : BaseSpecification<AccountEvent>
{
    public GetAllAccountEventSpecification(Guid eventId, params string[] includes)
    {
        Criteria = accountEvent => accountEvent.EventId == eventId;
        
        ApplyNoTrack(true);
        ApplyOrderByDescending(accountEvent => accountEvent.AccountFullName);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    public GetAllAccountEventSpecification(Guid eventId, int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = accountEvent => accountEvent.EventId == eventId;
        
        ApplyNoTrack(true);
        ApplyPaging(pageIndex, pageSize);
        ApplyOrderByDescending(accountEvent => accountEvent.AccountFullName);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}