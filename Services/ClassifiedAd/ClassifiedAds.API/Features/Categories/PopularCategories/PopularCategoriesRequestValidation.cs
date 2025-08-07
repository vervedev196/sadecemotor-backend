using FluentValidation;

namespace ClassifiedAds.API.Features.Categories.PopularCategories;

public class PopularCategoriesRequestValidation : AbstractValidator<PopularCategoriesRequest>
{
    public PopularCategoriesRequestValidation()
    {
        RuleFor(x => x.CategoryType).IsInEnum();
    }
}