using FluentValidation;

namespace ClassifiedAds.API.Features.Brands.GetAll;

public class GetAllBrandsRequestValidator: AbstractValidator<GetAllBrandsRequest>
{
    public GetAllBrandsRequestValidator()
    {
        RuleFor(request => request.PageSize).GreaterThan(0);
        RuleFor(request => request.PageIndex).GreaterThan(0);
    }
}