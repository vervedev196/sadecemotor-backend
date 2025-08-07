using FluentValidation;

namespace Social.API.Features.Events.DislikePost;

public class DislikeEventPostRequestValidator : AbstractValidator<DislikeEventPostRequest>
{
    public DislikeEventPostRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.EventId).NotEqual(Guid.Empty);
        RuleFor(request => request.EventPostId).NotEqual(Guid.Empty);
    }
}