using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetFilters;

public class GetFiltersRequestValidator : AbstractValidator<GetFiltersRequest>
{
    public GetFiltersRequestValidator()
    {
        RuleFor(request => request.CategoryId).NotEqual(Guid.Empty);
    }
}