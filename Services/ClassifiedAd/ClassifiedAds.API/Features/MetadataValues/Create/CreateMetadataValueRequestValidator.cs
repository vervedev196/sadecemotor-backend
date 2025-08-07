using FluentValidation;

namespace ClassifiedAds.API.Features.MetadataValues.Create;

public class CreateMetadataValueRequestValidator : AbstractValidator<CreateMetadataValueRequest>
{
    public CreateMetadataValueRequestValidator()
    {
        RuleFor(request => request.MetadataTypeId).NotEqual(Guid.Empty);
        RuleFor(request => request.Value).NotEmpty();
    }
}