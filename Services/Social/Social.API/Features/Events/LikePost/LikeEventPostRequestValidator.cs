using FluentValidation;

namespace Social.API.Features.Events.LikePost;

public class LikeEventPostRequestValidator : AbstractValidator<LikeEventPostRequest>
{
    public LikeEventPostRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.EventId).NotEqual(Guid.Empty);
        RuleFor(request => request.EventPostId).NotEqual(Guid.Empty);
    }
}