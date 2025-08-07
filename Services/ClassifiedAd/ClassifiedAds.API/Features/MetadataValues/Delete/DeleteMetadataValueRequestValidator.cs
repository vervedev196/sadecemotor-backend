using FluentValidation;

namespace ClassifiedAds.API.Features.MetadataValues.Delete;

public class DeleteMetadataValueRequestValidator : AbstractValidator<DeleteMetadataValueRequest>
{
    public DeleteMetadataValueRequestValidator()
    {
        RuleFor(request => request.MetadataValueId).NotEqual(Guid.Empty);
    }
}