using FluentValidation;

namespace Social.API.Features.Communities.DeleteComment;

public class DeleteCommentRequestValidator : AbstractValidator<DeleteCommentRequest>
{
    public DeleteCommentRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.CommunityId).NotEqual(Guid.Empty);
        RuleFor(request => request.CommentId).NotEqual(Guid.Empty);
    }
}