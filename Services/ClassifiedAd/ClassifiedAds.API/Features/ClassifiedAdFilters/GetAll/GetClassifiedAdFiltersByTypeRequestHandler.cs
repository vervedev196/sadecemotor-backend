using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdFilters;
using ClassifiedAds.Data.Relational.Specifications.VehicleTypes;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAdFilters.GetAll;

public class GetClassifiedAdFiltersByTypeRequestHandler(IClassifiedAdFilterRepository classifiedAdFilterRepository, IMapper mapper) : IRequestHandler<GetClassifiedAdFiltersByTypeRequest, Response<List<GetClassifiedAdFiltersByTypeResponse>>>
{
    public Task<Response<List<GetClassifiedAdFiltersByTypeResponse>>> Handle(GetClassifiedAdFiltersByTypeRequest request, CancellationToken cancellationToken)
    {
        var filtersSpecification = new GetClassifiedAdFiltersByTypeSpecification(request.FilterType);
        var filters = classifiedAdFilterRepository.GetAll(filtersSpecification).ToList();

        var result = mapper.Map<List<GetClassifiedAdFiltersByTypeResponse>>(filters);
        var response = new Response<List<GetClassifiedAdFiltersByTypeResponse>>(result);

        return Task.FromResult(response);
    }
}