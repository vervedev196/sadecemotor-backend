using FluentValidation;

namespace Social.API.Features.Events.Search;

public class SearchEventRequestValidator : AbstractValidator<SearchEventRequest>
{
    public SearchEventRequestValidator()
    {
        RuleFor(request => request.Keyword).NotEmpty();
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageIndex).LessThanOrEqualTo(100);
    }
}