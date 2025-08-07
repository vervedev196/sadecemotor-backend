using FluentValidation;

namespace Content.API.Features.AgreementVersions.GetAllDocuments;

public class GetAllAgreementDocumentsRequestValidator : AbstractValidator<GetAllAgreementDocumentsRequest>
{
    public GetAllAgreementDocumentsRequestValidator()
    {
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}