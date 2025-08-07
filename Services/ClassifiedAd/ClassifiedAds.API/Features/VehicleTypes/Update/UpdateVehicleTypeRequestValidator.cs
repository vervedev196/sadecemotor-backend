using FluentValidation;

namespace ClassifiedAds.API.Features.VehicleTypes.Update;

public class UpdateVehicleTypeRequestValidator : AbstractValidator<UpdateVehicleTypeRequest>
{
    public UpdateVehicleTypeRequestValidator()
    {
        RuleFor(x => x.VehicleTypeId).NotEmpty().NotNull();
        RuleFor(x => x.Name).NotEmpty();
    }
}