using FluentValidation;

namespace Social.API.Features.Posts.Search;

public class SearchPostRequestValidator : AbstractValidator<SearchPostRequest>
{
    public SearchPostRequestValidator()
    {
        RuleFor(request => request.Keyword).NotEmpty();
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).LessThanOrEqualTo(100);
    }
}