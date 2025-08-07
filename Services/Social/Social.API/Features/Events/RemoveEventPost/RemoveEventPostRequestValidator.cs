using FluentValidation;

namespace Social.API.Features.Events.RemoveEventPost;

public class RemoveEventPostRequestValidator : AbstractValidator<RemoveEventPostRequest>
{
    public RemoveEventPostRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.EventId).NotEqual(Guid.Empty);
        RuleFor(request => request.EventPostId).NotEqual(Guid.Empty);
    }
}