using FluentValidation;

namespace Social.API.Features.Events.Complain;

public class ComplainEventRequestValidator : AbstractValidator<ComplainEventRequest>
{
    public ComplainEventRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.EventId).NotEqual(Guid.Empty);
        RuleFor(request => request.Reason).NotEmpty();
    }
}