using FluentValidation;

namespace ClassifiedAds.API.Features.Categories.Search;

public class SearchCategoriesRequestValidator : AbstractValidator<SearchCategoriesRequest>
{
    public SearchCategoriesRequestValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThan(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }
}