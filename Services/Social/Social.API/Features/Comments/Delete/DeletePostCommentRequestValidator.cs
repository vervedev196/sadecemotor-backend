using FluentValidation;

namespace Social.API.Features.Comments.Delete;

public class DeletePostCommentRequestValidator : AbstractValidator<DeletePostCommentRequest>
{
    public DeletePostCommentRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.PostId).NotEqual(Guid.Empty);
        RuleFor(request => request.CommentId).NotEqual(Guid.Empty);
    }
}