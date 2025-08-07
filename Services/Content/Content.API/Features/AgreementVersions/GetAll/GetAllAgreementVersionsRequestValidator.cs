using FluentValidation;

namespace Content.API.Features.AgreementVersions.GetAll;

public class GetAllAgreementVersionsRequestValidator : AbstractValidator<GetAllAgreementVersionsRequest>
{
    public GetAllAgreementVersionsRequestValidator()
    {
        RuleFor(request => request.AgreementId).NotEmpty().NotEqual(Guid.Empty);
    }
}