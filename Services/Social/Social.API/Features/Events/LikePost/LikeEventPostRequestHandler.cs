using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.Social.Events;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Events;
using Social.Data.Relational.Specifications.PostLikes;

namespace Social.API.Features.Events.LikePost;

public class LikeEventPostRequestHandler(IEventRepository eventRepository, IEventPostRepository postRepository, IPostLikeRepository postLikeRepository, IBus bus)
    : IRequestHandler<LikeEventPostRequest>
{
    public async Task Handle(LikeEventPostRequest request, CancellationToken cancellationToken)
    {
        var hasEventSpecification = new GetEventByIdSpecification(request.EventId);
        var hasEvent = eventRepository.Any(hasEventSpecification);

        if (!hasEvent)
        {
            throw new EventNotFoundException(ErrorMessages.EventNotFound);
        }

        var hasPostLikeSpecification = new GetEventPostLikeByAccountIdSpecification(request.AccountId, request.EventPostId);
        var hasPostLike = postLikeRepository.Any(hasPostLikeSpecification);

        if (hasPostLike)
        {
            return;
        }

        var postLike = new PostLike(request.AccountId, null, request.EventPostId);
        postLikeRepository.Add(postLike);
        await postLikeRepository.SaveAsync(cancellationToken);

        await bus.Publish(new EventUpdated(request.EventId), cancellationToken);
    }
}