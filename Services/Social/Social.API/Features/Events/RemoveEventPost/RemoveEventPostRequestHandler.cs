using MediatR;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Contracts.Social.Events;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.EventPosts;
using Social.Data.Relational.Specifications.Events;

namespace Social.API.Features.Events.RemoveEventPost;

public class RemoveEventPostRequestHandler(MassTransit.IBus bus, IEventRepository eventRepository, IEventPostRepository eventPostRepository) : IRequestHandler<RemoveEventPostRequest>
{
    public async Task Handle(RemoveEventPostRequest request, CancellationToken cancellationToken)
    {
        var eventSpecification = new GetEventByIdSpecification(request.EventId);
        var @event = eventRepository.Get(eventSpecification);

        if (@event == null)
        {
            throw new EventNotFoundException(ErrorMessages.EventNotFound);
        }

        var eventPostSpecification = new GetEventPostByIdSpecification(request.EventPostId);
        var eventPost = eventPostRepository.Get(eventPostSpecification);

        if (eventPost == null)
        {
            throw new EventPostNotFoundException(ErrorMessages.EventPostNotFound);
        }

        if (eventPost.AccountId != request.AccountId && @event.OwnerId != request.AccountId && !request.Role.Contains(RoleNames.SuperAdmin))
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }

        eventPostRepository.Remove(eventPost);
        await eventPostRepository.SaveAsync(cancellationToken);
        await bus.Publish(new EventUpdated(request.EventId), cancellationToken);
    }
}