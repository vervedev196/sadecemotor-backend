using FluentValidation;

namespace ClassifiedAds.API.Features.VehicleTypes.Create;

public class CreateVehicleTypeRequestValidator : AbstractValidator<CreateVehicleTypeRequest>
{
    public CreateVehicleTypeRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Image).NotNull();
    }
}