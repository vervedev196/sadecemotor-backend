using FluentValidation;

namespace Social.API.Features.Events.GetComplainedEvents;

public class GetComplainedEventsRequestValidator : AbstractValidator<GetComplainedEventsRequest>
{
    public GetComplainedEventsRequestValidator()
    {
        RuleFor(p => p.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(p => p.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}