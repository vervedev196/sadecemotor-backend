using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.Social.Events;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Events;
using Social.Data.Relational.Specifications.PostLikes;

namespace Social.API.Features.Events.DislikePost;

public class DislikeEventPostRequestHandler(IEventRepository eventRepository, IEventPostRepository postRepository, IPostLikeRepository postLikeRepository, IBus bus)
    : IRequestHandler<DislikeEventPostRequest>
{
    public async Task Handle(DislikeEventPostRequest request, CancellationToken cancellationToken)
    {
        var hasEventSpecification = new GetEventByIdSpecification(request.EventId);
        var hasEvent = eventRepository.Any(hasEventSpecification);

        if (!hasEvent)
        {
            throw new EventNotFoundException(ErrorMessages.EventNotFound);
        }

        var postLikeSpecification = new GetEventPostLikeByAccountIdSpecification(request.AccountId, request.EventPostId);
        var postLike = postLikeRepository.Get(postLikeSpecification);

        if (postLike == null)
        {
            return;
        }
        
        postLikeRepository.Remove(postLike);
        await postLikeRepository.SaveAsync(cancellationToken);

        await bus.Publish(new EventUpdated(request.EventId), cancellationToken);
    }
}