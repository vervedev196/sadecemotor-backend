using FluentValidation;

namespace ClassifiedAds.API.Features.Motorcycles.Create;

public class CreateMotorcycleRequestValidator : AbstractValidator<CreateMotorcycleRequest>
{
    public CreateMotorcycleRequestValidator()
    {
        RuleFor(request => request.BrandId).NotEqual(Guid.Empty);
        RuleFor(request => request.BrandModelId).NotEqual(Guid.Empty);
        RuleFor(request => request.Name).NotEmpty();
    }
}