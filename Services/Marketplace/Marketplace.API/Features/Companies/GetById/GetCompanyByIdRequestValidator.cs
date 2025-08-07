using FluentValidation;

namespace Marketplace.API.Features.Companies.GetById;

public class GetCompanyByIdRequestValidator : AbstractValidator<GetCompanyByIdRequest>
{
    public GetCompanyByIdRequestValidator()
    {
        RuleFor(request => request.CompanyId).NotEqual(Guid.Empty);
    }
}