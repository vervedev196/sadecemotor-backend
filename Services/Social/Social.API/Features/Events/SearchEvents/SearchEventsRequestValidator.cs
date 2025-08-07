using FluentValidation;

namespace Social.API.Features.Events.SearchEvents;

public class SearchEventsRequestValidator : AbstractValidator<SearchEventsRequest>
{
    public SearchEventsRequestValidator()
    {
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}