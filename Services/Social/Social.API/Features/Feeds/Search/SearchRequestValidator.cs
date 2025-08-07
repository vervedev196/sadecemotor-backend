using FluentValidation;

namespace Social.API.Features.Feeds.Search;

public class SearchRequestValidator : AbstractValidator<SearchRequest>
{
    public SearchRequestValidator()
    {
        RuleFor(request => request.Keyword).NotEmpty();
    }
}