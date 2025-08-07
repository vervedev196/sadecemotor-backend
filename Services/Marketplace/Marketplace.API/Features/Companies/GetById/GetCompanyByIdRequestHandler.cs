using AutoMapper;
using MediatR;
using Marketplace.API.Constants;
using Marketplace.API.Exceptions;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.Companies;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.Companies.GetById;

public class GetCompanyByIdRequestHandler(ICompanyRepository companyRepository, IMapper mapper)
    : IRequestHandler<GetCompanyByIdRequest, Response<GetCompanyByIdResponse>>
{
    public Task<Response<GetCompanyByIdResponse>> Handle(GetCompanyByIdRequest request,
        CancellationToken cancellationToken)
    {
        var companySpecification = new GetCompanyByIdSpecification(request.CompanyId, "City", "Town");
        var company = companyRepository.Get(companySpecification);

        if (company == null)
        {
            throw new CompanyNotFoundException(ErrorMessages.CompanyNotFound);
        }

        var result = mapper.Map<GetCompanyByIdResponse>(company);

        var response = new Response<GetCompanyByIdResponse>(result);
        return Task.FromResult(response);
    }
}