using FluentValidation;

namespace ClassifiedAds.API.Features.Motorcycles.Update;

public class UpdateMotorcycleRequestValidator : AbstractValidator<UpdateMotorcycleRequest>
{
    public UpdateMotorcycleRequestValidator()
    {
        RuleFor(request => request.BrandId).NotEqual(Guid.Empty);
        RuleFor(request => request.BrandModelId).NotEqual(Guid.Empty);
        RuleFor(request => request.Name).NotEmpty();
    }
}