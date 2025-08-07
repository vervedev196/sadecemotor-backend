using FluentValidation;

namespace ClassifiedAds.API.Features.Motorcycles.Search;

public class SearchMotorcycleRequestValidator : AbstractValidator<SearchMotorcycleRequest>
{
    public SearchMotorcycleRequestValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThan(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
        RuleFor(x => x.BrandId).NotEqual(Guid.Empty);
        RuleFor(x => x.BrandModelId).NotEqual(Guid.Empty);
    }
}