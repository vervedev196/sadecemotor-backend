using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAdFilters.GetAll;

public class GetClassifiedAdFiltersByTypeRequestValidator : AbstractValidator<GetClassifiedAdFiltersByTypeRequest>
{
    public GetClassifiedAdFiltersByTypeRequestValidator()
    {
        RuleFor(r => r.FilterType).IsInEnum();
    }
}