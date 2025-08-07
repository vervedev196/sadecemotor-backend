using FluentValidation;

namespace ClassifiedAds.API.Features.MetadataTypes.Create;

public class CreateMetadataTypeRequestValidator : AbstractValidator<CreateMetadataTypeRequest>
{
    public CreateMetadataTypeRequestValidator()
    {
        RuleFor(request => request.CategoryId).NotEqual(Guid.Empty);
        RuleFor(request => request.Name).NotEmpty();
    }
}