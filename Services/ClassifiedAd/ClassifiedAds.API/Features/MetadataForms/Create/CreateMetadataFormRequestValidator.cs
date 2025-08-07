using FluentValidation;

namespace ClassifiedAds.API.Features.MetadataForms.Create;

public class CreateMetadataFormRequestValidator : AbstractValidator<CreateMetadataFormRequest>
{
    public CreateMetadataFormRequestValidator()
    {
        RuleFor(request => request.CategoryId).NotEqual(Guid.Empty);
        RuleFor(request => request.MetadataTypeId).NotEqual(Guid.Empty);
        RuleFor(request => request.Label).NotEmpty();
        RuleFor(request => request.ControlType).IsInEnum();
        RuleFor(request => request.FormType).IsInEnum();
    }
}