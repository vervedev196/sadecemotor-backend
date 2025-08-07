using FluentValidation;

namespace Marketplace.API.Features.OpportunityCategories.GetSubCategory;

public class GetSubCategoriesRequestValidator : AbstractValidator<GetSubCategoriesRequest>
{
    public GetSubCategoriesRequestValidator()
    {
        RuleFor(x => x.OpportunityCategoryId).NotEmpty();
    }
}