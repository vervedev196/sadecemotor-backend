using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.Social.Events;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.CommentLikes;
using Social.Data.Relational.Specifications.EventPosts;
using Social.Data.Relational.Specifications.Events;

namespace Social.API.Features.Events.LikeComment;

public class LikeEventPostCommentRequestHandler(
    IBus bus,
    IEventRepository eventRepository,
    IEventPostRepository eventPostRepository,
    ICommentLikeRepository commentLikeRepository)
    : IRequestHandler<LikeEventPostCommentRequest>
{
    public async Task Handle(LikeEventPostCommentRequest request, CancellationToken cancellationToken)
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

        var hasCommentLikeSpecification = new GetCommentLikeByAccountIdSpecification(request.AccountId, request.CommentId);
        var hasComment = commentLikeRepository.Any(hasCommentLikeSpecification);

        if (hasComment)
        {
            return;
        }

        var commentLike = new CommentLike(request.AccountId, request.CommentId);
        commentLikeRepository.Add(commentLike);
        await commentLikeRepository.SaveAsync(cancellationToken);

        await bus.Publish(new EventUpdated(request.EventId), cancellationToken);
    }
}