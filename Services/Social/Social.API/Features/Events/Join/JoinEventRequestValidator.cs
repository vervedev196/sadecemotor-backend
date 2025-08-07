using FluentValidation;

namespace Social.API.Features.Events.Join;

public class JoinEventRequestValidator : AbstractValidator<JoinEventRequest>
{
    public JoinEventRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.EventId).NotEqual(Guid.Empty);
    }
}