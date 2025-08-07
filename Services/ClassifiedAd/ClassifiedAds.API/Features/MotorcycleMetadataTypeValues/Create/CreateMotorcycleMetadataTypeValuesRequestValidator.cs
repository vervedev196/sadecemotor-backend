using FluentValidation;

namespace ClassifiedAds.API.Features.MotorcycleMetadataTypeValues.Create;

public class
    CreateMotorcycleMetadataTypeValuesRequestValidator : AbstractValidator<CreateMotorcycleMetadataTypeValuesRequest>
{
    public CreateMotorcycleMetadataTypeValuesRequestValidator()
    {
        RuleFor(request => request.MotorcycleId).NotEqual(Guid.Empty);
        RuleForEach(request => request.Values).ChildRules(values =>
        {
            values.RuleFor(value => value.MetadataTypeId).NotEqual(Guid.Empty);
            values.RuleFor(value => value.MetadataValueId).NotEqual(Guid.Empty);
        });
    }
}