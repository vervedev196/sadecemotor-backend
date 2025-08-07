using FluentValidation;

namespace Social.API.Features.Events.LikeComment;

public class LikeEventPostCommentRequestValidator : AbstractValidator<LikeEventPostCommentRequest>
{
    public LikeEventPostCommentRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.EventId).NotEqual(Guid.Empty);
        RuleFor(request => request.EventPostId).NotEqual(Guid.Empty);
        RuleFor(request => request.CommentId).NotEqual(Guid.Empty);
    }
}