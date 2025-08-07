using ClassifiedAds.API.Features.AcceleratePackagePrices.Update;
using FluentValidation;

namespace ClassifiedAds.API.Features.AcceleratePackagePrices.Update;

public class UpdateAcceleratePriceRequestValidator : AbstractValidator<UpdateAcceleratePackagePriceRequest>
{
    public UpdateAcceleratePriceRequestValidator()
    {
        RuleFor(request => request.AcceleratePackagePriceId).NotEqual(Guid.Empty);
    }
}