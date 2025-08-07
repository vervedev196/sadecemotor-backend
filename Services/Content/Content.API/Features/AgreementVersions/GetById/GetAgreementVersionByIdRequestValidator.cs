using FluentValidation;

namespace Content.API.Features.AgreementVersions.GetById;

public class GetAgreementVersionByIdRequestValidator : AbstractValidator<GetAgreementVersionByIdRequest>
{
    public GetAgreementVersionByIdRequestValidator()
    {
        RuleFor(p => p.AgreementVersionId).NotEqual(Guid.Empty);
    }
}