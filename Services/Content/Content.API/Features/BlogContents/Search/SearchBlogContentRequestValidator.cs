using FluentValidation;

namespace Content.API.Features.BlogContents.Search;

public class SearchBlogContentRequestValidator : AbstractValidator<SearchBlogContentRequest>
{
    public SearchBlogContentRequestValidator()
    {
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
        RuleFor(p => p.Status).IsInEnum().When(p => p.Status.HasValue);
    }
}