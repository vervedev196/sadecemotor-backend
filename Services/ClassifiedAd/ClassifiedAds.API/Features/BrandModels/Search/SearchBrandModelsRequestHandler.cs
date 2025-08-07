using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.BrandModels;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.BrandModels.Search;

public class SearchBrandModelsRequestHandler(IBrandModelRepository brandModelRepository, IMapper mapper) : IRequestHandler<SearchBrandModelsRequest, PagedResponse<SearchBrandModelsResponse>>
{
    public Task<PagedResponse<SearchBrandModelsResponse>> Handle(SearchBrandModelsRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex - 1;
        var brandModelsSpecification = new GetBrandModelsByNameAndBrandIdSpecification(request.BrandId, request.SearchTerm, pageIndex, request.PageSize, "Brand","VehicleType");
        var brandModels = brandModelRepository.GetAll(brandModelsSpecification);
        var count = brandModelRepository.Count(brandModelsSpecification);

        var result = mapper.Map<List<SearchBrandModelsResponse>>(brandModels);
        var response = new PagedResponse<SearchBrandModelsResponse>(result, count, request.PageIndex, request.PageSize);

        return Task.FromResult(response);
    }
}