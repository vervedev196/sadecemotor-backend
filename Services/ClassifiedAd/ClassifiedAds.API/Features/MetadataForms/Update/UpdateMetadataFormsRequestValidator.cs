using FluentValidation;

namespace ClassifiedAds.API.Features.MetadataForms.Update;

public class UpdateMetadataFormsRequestValidator : AbstractValidator<UpdateMetadataFormsRequest>
{
    public UpdateMetadataFormsRequestValidator()
    {
        RuleFor(request => request.MetadataFormId).NotEqual(Guid.Empty);
        RuleFor(request => request.Label).NotEmpty();
        RuleFor(request => request.ControlType).IsInEnum();
        RuleFor(request => request.FormType).IsInEnum();
        RuleFor(request => request.Order).GreaterThan(0);
        RuleFor(request => request.MaskType).IsInEnum().When(request => !string.IsNullOrEmpty(request.Mask));
    }
}