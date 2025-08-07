using FluentValidation;

namespace ClassifiedAds.API.Features.MetadataValues.Update;

public class UpdateMetadataValueRequestValidator : AbstractValidator<UpdateMetadataValueRequest>
{
    public UpdateMetadataValueRequestValidator()
    {
        RuleFor(request => request.MetadataValueId).NotEqual(Guid.Empty);
        RuleFor(request => request.Value).NotEmpty();
    }
}