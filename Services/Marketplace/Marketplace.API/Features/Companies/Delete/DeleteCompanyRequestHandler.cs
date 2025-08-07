using MediatR;
using Marketplace.API.Constants;
using Marketplace.API.Exceptions;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.Companies;

namespace Marketplace.API.Features.Companies.Delete;

public class DeleteCompanyRequestHandler(ICompanyRepository companyRepository)
    : IRequestHandler<DeleteCompanyRequest>
{
    public async Task Handle(DeleteCompanyRequest request, CancellationToken cancellationToken)
    {
        var companySpecification = new GetCompanyByIdSpecification(request.CompanyId);
        var company = companyRepository.Get(companySpecification);

        if (company == null)
        {
            throw new CompanyNotFoundException(ErrorMessages.CompanyNotFound);
        }

        company.Delete(request.DeletedBy);
        companyRepository.Update(company);
        await companyRepository.SaveAsync(cancellationToken);
    }
}