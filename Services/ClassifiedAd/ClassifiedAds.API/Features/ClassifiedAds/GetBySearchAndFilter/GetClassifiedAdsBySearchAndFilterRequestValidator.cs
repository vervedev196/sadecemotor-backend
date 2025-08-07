using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetBySearchAndFilter;

public class GetClassifiedAdsBySearchAndFilterRequestValidator : AbstractValidator<GetClassifiedAdsBySearchAndFilterRequest>
{
    public GetClassifiedAdsBySearchAndFilterRequestValidator()
    {
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}