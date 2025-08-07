using FluentValidation;

namespace Social.API.Features.Posts.Complain;

public class PostComplainRequestValidator : AbstractValidator<PostComplainRequest>
{
    public PostComplainRequestValidator()
    {
        RuleFor(request => request.PostId).NotEqual(Guid.Empty);
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.Reason).NotEmpty();
    }
}