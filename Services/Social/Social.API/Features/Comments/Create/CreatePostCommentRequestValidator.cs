using FluentValidation;

namespace Social.API.Features.Comments.Create;

public class CreatePostCommentRequestValidator : AbstractValidator<CreatePostCommentRequest>
{
    public CreatePostCommentRequestValidator()
    {
        RuleFor(request => request.Message).NotEmpty();
    }
}