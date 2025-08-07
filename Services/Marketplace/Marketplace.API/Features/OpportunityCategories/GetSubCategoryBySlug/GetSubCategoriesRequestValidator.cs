using FluentValidation;

namespace Marketplace.API.Features.OpportunityCategories.GetSubCategoryBySlug;

public class GetSubCategoriesRequestValidator : AbstractValidator<GetSubCategoriesBySlugRequest>
{
    public GetSubCategoriesRequestValidator()
    {
        RuleFor(x => x.Slug).NotEmpty();
    }
}