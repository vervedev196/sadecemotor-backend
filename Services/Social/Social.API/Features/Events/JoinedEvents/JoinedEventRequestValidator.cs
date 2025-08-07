using FluentValidation;

namespace Social.API.Features.Events.JoinedEvents;

public class JoinedEventRequestValidator : AbstractValidator<JoinedEventRequest>
{
    public JoinedEventRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}