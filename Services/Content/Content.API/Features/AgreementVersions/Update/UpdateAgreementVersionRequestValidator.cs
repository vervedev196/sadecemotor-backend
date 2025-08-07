using FluentValidation;

namespace Content.API.Features.AgreementVersions.Update;

public class UpdateAgreementVersionRequestValidator : AbstractValidator<UpdateAgreementVersionRequest>
{
    public UpdateAgreementVersionRequestValidator()
    {
        RuleFor(request => request.Content).NotEmpty();
    }
}