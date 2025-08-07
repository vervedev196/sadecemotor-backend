using MassTransit;
using MediatR;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Contracts.Social.Events;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Events;

namespace Social.API.Features.Events.DeleteEventImage;

public class DeleteEventImageRequestHandler(IBus bus,
    IEventRepository eventRepository, 
    IAccountEventRepository accountEventRepository) : IRequestHandler<DeleteEventImageRequest>
{
    public async Task Handle(DeleteEventImageRequest request, CancellationToken cancellationToken)
    {
        var @eventSpecification = new GetEventByIdSpecification(request.EventId);
        var @event = eventRepository.Get(eventSpecification);
        if (@event == null)
        {
            throw new EventNotFoundException(ErrorMessages.EventNotFound);
        }
        
        if (@event.OwnerId != request.AccountId && !request.Role.Contains(RoleNames.SuperAdmin))
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }
        
        if (string.IsNullOrEmpty(@event.ImageUrl))
        {
            throw new EventImageNotFoundException(ErrorMessages.EventImageNotFound);
        }

        @event.RemoveImage();
        eventRepository.Update(@event);
        await eventRepository.SaveAsync(cancellationToken);
        
        await bus.Publish(new EventUpdated(request.EventId), cancellationToken);
    }
}