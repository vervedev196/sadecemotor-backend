using FluentValidation;

namespace Social.API.Features.Posts.Likes;

public class LikePostRequestValidator : AbstractValidator<LikePostRequest>
{
    public LikePostRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.PostId).NotEqual(Guid.Empty);
    }
}