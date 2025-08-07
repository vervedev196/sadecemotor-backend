using FluentValidation;

namespace Social.API.Features.Events.GetPopularEvents;

public class GetPopularEventsRequestValidator : AbstractValidator<GetPopularEventsRequest>
{
    public GetPopularEventsRequestValidator()
    {
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}