using MediatR;
using SadeceMotor.Shared.Contracts.Social.Events;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Comments;
using Social.Data.Relational.Specifications.EventPosts;
using Social.Data.Relational.Specifications.Events;

namespace Social.API.Features.Events.CreateComment;

public class CreateEventPostCommentRequestHandler(
    MassTransit.IBus bus,
    IEventRepository eventRepository, 
    IEventPostRepository eventPostRepository, 
    ICommentRepository commentRepository)
    : IRequestHandler<CreateEventPostCommentRequest, Response<CreateEventPostCommentResponse>>
{
    public async Task<Response<CreateEventPostCommentResponse>> Handle(CreateEventPostCommentRequest request, CancellationToken cancellationToken)
    {
        var identity = await IdentityGrpcClient.GetAccountById(request.AccountId, cancellationToken);
        if (identity == null)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        var fullName = $"{identity.FirstName} {identity.LastName}";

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

        if (request.ParentCommentId.HasValue)
        {
            var commentSpecification = new GetCommentByEventPostIdSpecification(request.EventPostId, request.ParentCommentId.Value);
            var parentComment = commentRepository.Get(commentSpecification);
            if (parentComment == null)
            {
                throw new CommentNotFoundException(ErrorMessages.CommentNotFound);
            }
        }

        var comment = new Comment(request.AccountId, null, request.EventPostId, request.ParentCommentId, request.Message, request.CreatedBy);
        comment.ChangeAccountInformation(fullName, identity.ImageUrl, identity.UserName);
        commentRepository.Add(comment);

        await commentRepository.SaveAsync(cancellationToken);
        await bus.Publish(new EventUpdated(request.EventId), cancellationToken);

        var result = new CreateEventPostCommentResponse
        {
            EventPostId = request.EventPostId,
            CommentId = comment.CommentId,
            Message = comment.Message,
            CreatedAt = comment.CreatedUtc,
            FullName = comment.FullName,
            ProfilePicture = comment.ProfilePicture?.ToAbsoluteUrl(),
            Username = comment.Username
        };

        var response = new Response<CreateEventPostCommentResponse>(result);
        return response;
    }
}