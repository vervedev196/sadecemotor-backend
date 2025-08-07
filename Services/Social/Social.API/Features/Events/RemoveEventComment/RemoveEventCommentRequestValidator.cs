using FluentValidation;

namespace Social.API.Features.Events.RemoveEventComment;

public class RemoveEventCommentRequestValidator : AbstractValidator<RemoveEventCommentRequest>
{
    public RemoveEventCommentRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.EventId).NotEqual(Guid.Empty);
        RuleFor(request => request.EventPostId).NotEqual(Guid.Empty);
        RuleFor(request => request.CommentId).NotEqual(Guid.Empty);
    }
}