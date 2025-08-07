using FluentValidation;

namespace ClassifiedAds.API.Features.AcceleratePackagePrices.GetAll;

public class GetAllAcceleratePackagePricesRequestValidator : AbstractValidator<GetAllAcceleratePackagePricesRequest>
{
    public GetAllAcceleratePackagePricesRequestValidator()
    {
        RuleFor(request => request.CategoryId).NotEqual(Guid.Empty);
    }
}