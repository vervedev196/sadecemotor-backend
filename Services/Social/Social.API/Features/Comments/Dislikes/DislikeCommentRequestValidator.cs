using FluentValidation;

namespace Social.API.Features.Comments.Dislikes;

public class DislikeCommentRequestValidator : AbstractValidator<DislikeCommentRequest>
{
    public DislikeCommentRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.CommentId).NotEqual(Guid.Empty);
    }
}