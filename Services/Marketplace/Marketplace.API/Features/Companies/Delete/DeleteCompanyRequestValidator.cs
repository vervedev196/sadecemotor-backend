using FluentValidation;

namespace Marketplace.API.Features.Companies.Delete;

public class DeleteCompanyRequestValidator : AbstractValidator<DeleteCompanyRequest>
{
    public DeleteCompanyRequestValidator()
    {
        RuleFor(request => request.CompanyId).NotEqual(Guid.Empty);
    }
}