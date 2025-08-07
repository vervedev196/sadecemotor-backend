using FluentValidation;

namespace Social.API.Features.Events.Share;

public class ShareEventRequestValidator : AbstractValidator<ShareEventRequest>
{
    public ShareEventRequestValidator()
    {
        RuleFor(request => request.EventId).NotEqual(Guid.Empty);
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.Message).NotEmpty().MaximumLength(340);
    }
}