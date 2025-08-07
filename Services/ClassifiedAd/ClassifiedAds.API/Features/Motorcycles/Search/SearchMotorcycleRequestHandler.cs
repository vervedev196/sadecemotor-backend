using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.Motorcycles;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Motorcycles.Search;

public class SearchMotorcycleRequestHandler(IMotorcycleRepository motorcycleRepository, IMapper mapper)
    : IRequestHandler<SearchMotorcycleRequest, PagedResponse<SearchMotorcycleResponse>>
{
    public Task<PagedResponse<SearchMotorcycleResponse>> Handle(SearchMotorcycleRequest request,
        CancellationToken cancellationToken)
    {
        var motorcyclesSpecification = new SearchMotorcycleSpecification(request.SearchTerm, request.BrandId, request.BrandModelId, request.PageIndex - 1, request.PageSize, "Brand", "BrandModel");
        var motorcycles = motorcycleRepository.GetAll(motorcyclesSpecification);
        var motorcyclesCount = motorcycleRepository.Count(motorcyclesSpecification);

        var result = mapper.Map<List<SearchMotorcycleResponse>>(motorcycles);
        var response =
            new PagedResponse<SearchMotorcycleResponse>(result, motorcyclesCount, request.PageIndex, request.PageSize);

        return Task.FromResult(response);
    }
}