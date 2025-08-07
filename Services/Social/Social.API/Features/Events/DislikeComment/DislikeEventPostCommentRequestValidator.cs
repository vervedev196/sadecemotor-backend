using FluentValidation;

namespace Social.API.Features.Events.DislikeComment;

public class DislikeEventPostCommentRequestValidator : AbstractValidator<DislikeEventPostCommentRequest>
{
    public DislikeEventPostCommentRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.EventId).NotEqual(Guid.Empty);
        RuleFor(request => request.EventPostId).NotEqual(Guid.Empty);
        RuleFor(request => request.CommentId).NotEqual(Guid.Empty);
    }
}