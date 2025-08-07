using FluentValidation;

namespace Identity.API.Features.BusinessAccounts.DeleteTaxCertificate;

public class DeleteTaxCertificateRequestValidator : AbstractValidator<DeleteTaxCertificateRequest>
{
    public DeleteTaxCertificateRequestValidator()
    {
        RuleFor(p => p.AccountId).NotEqual(Guid.Empty);
    }
}