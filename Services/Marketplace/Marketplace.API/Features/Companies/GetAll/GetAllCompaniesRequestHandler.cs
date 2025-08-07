using AutoMapper;
using MediatR;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.Companies;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.Companies.GetAll;

public class GetAllCompaniesRequestHandler(ICompanyRepository companyRepository, IMapper mapper)
    : IRequestHandler<GetAllCompaniesRequest, PagedResponse<GetAllCompaniesResponse>>
{
    public Task<PagedResponse<GetAllCompaniesResponse>> Handle(GetAllCompaniesRequest request,
        CancellationToken cancellationToken)
    {
        var companiesSpecification = new GetCompanyByFilterSpecification(request.SearchTerm, request.CityId,
            request.TownId, request.StatusType, request.PageIndex - 1, request.PageSize, "City", "Town");
        var companies = companyRepository.GetAll(companiesSpecification);
        var companiesCount = companyRepository.Count(companiesSpecification);

        var result = mapper.Map<List<GetAllCompaniesResponse>>(companies);

        var response =
            new PagedResponse<GetAllCompaniesResponse>(result, companiesCount, request.PageIndex, request.PageSize);

        return Task.FromResult(response);
    }
}