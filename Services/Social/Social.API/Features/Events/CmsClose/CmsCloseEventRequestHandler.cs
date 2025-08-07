using MediatR;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Contracts.Social.Events;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Events;

namespace Social.API.Features.Events.CmsClose;

public class CmsCloseEventRequestHandler(
    MassTransit.IBus bus,
    IEventRepository eventRepository)
    : IRequestHandler<CmsCloseEventRequest>
{
    public async Task Handle(CmsCloseEventRequest request, CancellationToken cancellationToken)
    {
        if (!request.Role.Contains(RoleNames.SuperAdmin))
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }

        var eventSpecification = new GetEventByIdSpecification(request.EventId);
        var @event = eventRepository.Get(eventSpecification);

        if (@event == null)
        {
            throw new EventNotFoundException(ErrorMessages.EventNotFound);
        }

        @event.Close(request.Reason);
        @event.DeletedBy = request.DeletedBy;

        eventRepository.Remove(@event);
        await eventRepository.SaveAsync(cancellationToken);
        await bus.Publish(new EventDeleted(request.EventId), cancellationToken);
    }
}