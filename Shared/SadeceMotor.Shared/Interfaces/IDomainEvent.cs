using MediatR;

namespace SadeceMotor.Shared.Interfaces;

public interface IDomainEvent : INotification, IEvent
{
    public DateTime OccurredAt { get; }
}