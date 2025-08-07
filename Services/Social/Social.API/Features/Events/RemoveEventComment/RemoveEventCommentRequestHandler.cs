using MediatR;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Contracts.Social.Events;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Comments;
using Social.Data.Relational.Specifications.EventPosts;
using Social.Data.Relational.Specifications.Events;

namespace Social.API.Features.Events.RemoveEventComment;

public class RemoveEventCommentRequestHandler(MassTransit.IBus bus, IEventRepository eventRepository, IEventPostRepository eventPostRepository, ICommentRepository commentRepository)
    : IRequestHandler<RemoveEventCommentRequest>
{
    public async Task Handle(RemoveEventCommentRequest request, CancellationToken cancellationToken)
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

        var commentSpecification = new GetCommentByIdSpecification(request.CommentId);
        var comment = commentRepository.Get(commentSpecification);

        if (comment == null)
        {
            throw new CommentNotFoundException(ErrorMessages.CommentNotFound);
        }
        
        if (comment.AccountId != request.AccountId && @event.OwnerId != request.AccountId && !request.Role.Contains(RoleNames.SuperAdmin))
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }

        commentRepository.Remove(comment);
        await eventPostRepository.SaveAsync(cancellationToken);
        await bus.Publish(new EventUpdated(request.EventId), cancellationToken);
    }
}