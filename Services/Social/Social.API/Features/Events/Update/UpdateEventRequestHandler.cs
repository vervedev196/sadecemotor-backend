using MassTransit;
using MediatR;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Contracts.Social.Events;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Events;

namespace Social.API.Features.Events.Update;

public class UpdateEventRequestHandler(IEventRepository eventRepository, IBus bus) : IRequestHandler<UpdateEventRequest>
{
    public async Task Handle(UpdateEventRequest request, CancellationToken cancellationToken)
    {
        var eventSpecification = new GetEventByIdSpecification(request.EventId);
        var @event = eventRepository.Get(eventSpecification);
        if (@event == null)
        {
            throw new EventNotFoundException(ErrorMessages.EventNotFound);
        }

        if (@event.OwnerId != request.AccountId && !request.Role.Contains(RoleNames.SuperAdmin))
        {
            throw new EventUnauthorizedException(ErrorMessages.EventUnauthorized);
        }

        @event.Update(request.Title, request.Description, request.Location, request.StartDate, request.EndDate, request.Type, request.Latitude, request.Longitude, request.ModifiedBy);
        
        string? imageUrl = @event.ImageUrl;
        if (!string.IsNullOrEmpty(request.ImageUrl))
        {
            imageUrl = request.ImageUrl;
            @event.UpdateImageUrl(imageUrl, request.ModifiedBy);
        }

        string? croppedImageUrl = @event.CroppedImageUrl;
        if (!string.IsNullOrEmpty(request.CroppedImageUrl))
        {
            croppedImageUrl = request.CroppedImageUrl;
            @event.UpdateCroppedImageUrl(croppedImageUrl, request.ModifiedBy);
        }

        
        eventRepository.Update(@event);
        await eventRepository.SaveAsync(cancellationToken);
        
        await bus.Publish(new EventUpdated(request.EventId), cancellationToken);
    }
}