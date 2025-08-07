using FluentValidation;

namespace ClassifiedAds.API.Features.BrandModels.PopularModels;

public class PopularModelsRequestValidation : AbstractValidator<PopularModelsRequest>
{
    public PopularModelsRequestValidation()
    {
        RuleFor(x => x.CategoryType).IsInEnum();
    }
}