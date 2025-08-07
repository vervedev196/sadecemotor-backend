using Marketplace.API.Constants;
using Marketplace.API.Exceptions;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.Companies;
using MediatR;

namespace Marketplace.API.Features.Companies.ChangeStatus
{
    public class CompanyChangeStatusRequestHandler(ICompanyRepository companyRepository) : IRequestHandler<CompanyChangeStatusRequest>
    {
        public async Task Handle(CompanyChangeStatusRequest request, CancellationToken cancellationToken)
        {
            var companySpecification = new GetCompanyByIdSpecification(request.CompanyId);
            var company = companyRepository.Get(companySpecification);

            if (company == null)
            {
                throw new CompanyNotFoundException(ErrorMessages.CompanyNotFound);
            }

            company.ChangeStatusType(request.StatusType, request.ModifiedBy);

            companyRepository.Update(company);
            await companyRepository.SaveAsync(cancellationToken);
        }
    }
}
