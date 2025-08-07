using AutoMapper;
using MediatR;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.Cities;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.Cities.GetAll;

public class GetAllCitiesRequestHandler(ICityRepository cityRepository, IMapper mapper)
    : IRequestHandler<GetAllCitiesRequest, Response<List<GetAllCitiesResponse>>>
{
    public Task<Response<List<GetAllCitiesResponse>>> Handle(GetAllCitiesRequest request,
        CancellationToken cancellationToken)
    {
        var citiesSpecification = new GetAllCitiesSpecification();
        var cities = cityRepository.GetAll(citiesSpecification);

        var result = mapper.Map<List<GetAllCitiesResponse>>(cities);
        var response = new Response<List<GetAllCitiesResponse>>(result);

        return Task.FromResult(response);
    }
}