using SadeceMotor.Shared.Interfaces;

namespace SadeceMotor.Shared.EntityFramework.Abstractions;

public abstract class Entity : IAuditableEntity, IEntity, ISoftDelete
{
    private readonly List<IEvent> _domainEvents = [];
    public IEnumerable<IEvent> DomainEvents => _domainEvents;
    
    public DateTime CreatedUtc { get; set; }
    public string? CreatedBy { get; set; }
    
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedUtc { get; set; }
    
    public string? DeletedBy { get; set; }
    public DateTime? DeletedUtc { get; set; }
        
    public void AddDomainEvent(IEvent eventItem)
    {
        _domainEvents.Add(eventItem);
    }

    public void RemoveDomainEvent(IDomainEvent eventItem)
    {
        _domainEvents.Remove(eventItem);
    }
        
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}