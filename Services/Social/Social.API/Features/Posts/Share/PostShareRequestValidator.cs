using FluentValidation;

namespace Social.API.Features.Posts.Share;

public class PostShareRequestValidator : AbstractValidator<PostShareRequest>
{
    public PostShareRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.PostId).NotEqual(Guid.Empty);
        RuleFor(request => request.Content).NotEmpty().MaximumLength(340).MinimumLength(1);
    }
}