using FluentValidation;

namespace ClassifiedAds.API.Features.BrandModels.Create;

public class CreateBrandModelRequestValidator : AbstractValidator<CreateBrandModelRequest>
{
    public CreateBrandModelRequestValidator()
    {
        RuleFor(request => request.BrandId).NotEqual(Guid.Empty);
        RuleFor(request => request.VehicleTypeId).NotEqual(Guid.Empty);
        RuleFor(request => request.Name).NotEmpty();
    }
}