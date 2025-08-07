using MediatR;
using SadeceMotor.Shared.Contracts.Social.Events;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.AccountEvents;
using Social.Data.Relational.Specifications.Events;

namespace Social.API.Features.Events.Close;

public class CloseEventRequestHandler(
    MassTransit.IBus bus,
    IEventRepository eventRepository,
    IAccountEventRepository accountEventRepository)
    : IRequestHandler<CloseEventRequest>
{
    public async Task Handle(CloseEventRequest request, CancellationToken cancellationToken)
    {
        var eventSpecification = new GetEventByIdSpecification(request.EventId);
        var @event = eventRepository.Get(eventSpecification);

        if (@event == null)
        {
            throw new EventNotFoundException(ErrorMessages.EventNotFound);
        }

        if (@event.StartDate <= DateTime.UtcNow)
        {
            throw new EventCanNotBeClosedException(ErrorMessages.EventCanNotBeClosed);
        }

        var accountEventSpecification = new GetAccountEventSpecification(request.EventId, request.AccountId);
        var accountEvent = accountEventRepository.Get(accountEventSpecification);

        if (accountEvent == null)
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }

        if (@event.OwnerId != request.AccountId)
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }

        @event.Close(request.Reason);
        @event.DeletedBy = request.DeletedBy;
        accountEvent.DeletedBy = request.DeletedBy;

        eventRepository.Remove(@event);
        await eventRepository.SaveAsync(cancellationToken);
        await bus.Publish(new EventDeleted(request.EventId), cancellationToken);
    }
}