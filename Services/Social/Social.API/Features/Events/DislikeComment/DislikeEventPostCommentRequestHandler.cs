using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.Social.Events;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.CommentLikes;
using Social.Data.Relational.Specifications.EventPosts;
using Social.Data.Relational.Specifications.Events;

namespace Social.API.Features.Events.DislikeComment;

public class DislikeEventPostCommentRequestHandler(
    IBus bus,
    IEventRepository eventRepository,
    IEventPostRepository eventPostRepository,
    ICommentLikeRepository commentLikeRepository)
    : IRequestHandler<DislikeEventPostCommentRequest>
{
    public async Task Handle(DislikeEventPostCommentRequest request, CancellationToken cancellationToken)
    {
        var hasEventSpecification = new GetEventByIdSpecification(request.EventId);
        var hasEvent = eventRepository.Any(hasEventSpecification);

        if (!hasEvent)
        {
            throw new EventNotFoundException(ErrorMessages.EventNotFound);
        }

        var hasEventPostSpecification = new GetEventPostByIdSpecification(request.EventPostId);
        var hasEventPost = eventPostRepository.Any(hasEventPostSpecification);

        if (!hasEventPost)
        {
            throw new EventPostNotFoundException(ErrorMessages.EventPostNotFound);
        }

        var commentLikeSpecification = new GetCommentLikeByAccountIdSpecification(request.AccountId, request.CommentId);
        var commentLike = commentLikeRepository.Get(commentLikeSpecification);

        if (commentLike == null)
        {
            return;
        }
        
        commentLikeRepository.Remove(commentLike);
        await commentLikeRepository.SaveAsync(cancellationToken);

        await bus.Publish(new EventUpdated(request.EventId), cancellationToken);
    }
}