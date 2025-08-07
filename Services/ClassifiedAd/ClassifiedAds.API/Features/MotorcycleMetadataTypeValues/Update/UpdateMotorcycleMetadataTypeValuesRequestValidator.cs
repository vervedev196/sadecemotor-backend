using FluentValidation;

namespace ClassifiedAds.API.Features.MotorcycleMetadataTypeValues.Update;

public class UpdateMotorcycleMetadataTypeValuesRequestValidator: AbstractValidator<UpdateMotorcycleMetadataTypeValuesRequest>
{
    public UpdateMotorcycleMetadataTypeValuesRequestValidator()
    {
        RuleFor(request => request.MotorcycleMetadataTypeValueId).NotEqual(Guid.Empty);
        RuleFor(request => request.MetadataValueId).NotNull().NotEqual(Guid.Empty);
    }
}