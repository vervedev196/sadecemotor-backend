using FluentValidation;

namespace Social.API.Features.Posts.Dislikes;

public class DislikePostRequestValidator : AbstractValidator<DislikePostRequest>
{
    public DislikePostRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.PostId).NotEqual(Guid.Empty);
    }
}