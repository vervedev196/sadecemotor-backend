using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.Brands;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Brands.GetAll;

public class GetAllBrandsRequestHandler (IBrandRepository brandRepository, IMapper mapper): IRequestHandler<GetAllBrandsRequest, PagedResponse<GetAllBrandsResponse>>
{
    public Task<PagedResponse<GetAllBrandsResponse>> Handle(GetAllBrandsRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex - 1;
        var brandSearchSpecification = new GetBrandsSearchByNameSpecification(request.SearchTerm, pageIndex, request.PageSize, "Category");
        var brands = brandRepository.GetAll(brandSearchSpecification);
        var count = brandRepository.Count(brandSearchSpecification);

        var result = mapper.Map<List<GetAllBrandsResponse>>(brands);
        var response = new PagedResponse<GetAllBrandsResponse>(result, count, request.PageIndex, request.PageSize);

        return Task.FromResult(response);
    }
}