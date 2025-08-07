using FluentValidation;

namespace ClassifiedAds.API.Features.BrandModels.Search;

public class SearchBrandModelsRequestValidator : AbstractValidator<SearchBrandModelsRequest>
{
    public SearchBrandModelsRequestValidator()
    {
        RuleFor(request => request.BrandId).NotEqual(Guid.Empty);
        RuleFor(request => request.PageIndex).GreaterThan(0);
        RuleFor(request => request.PageSize).GreaterThan(0);
    }
}