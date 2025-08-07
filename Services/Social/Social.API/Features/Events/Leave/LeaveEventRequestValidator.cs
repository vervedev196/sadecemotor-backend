using FluentValidation;

namespace Social.API.Features.Events.Leave;

public class LeaveEventRequestValidator : AbstractValidator<LeaveEventRequest>
{
    public LeaveEventRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.EventId).NotEqual(Guid.Empty);
    }
}