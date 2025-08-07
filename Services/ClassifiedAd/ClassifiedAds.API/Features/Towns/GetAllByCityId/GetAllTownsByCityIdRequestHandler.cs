using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.Towns;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Towns.GetAllByCityId;

public class GetAllTownsByCityIdRequestHandler(ITownRepository townRepository, IMapper mapper) : IRequestHandler<GetAllTownsByCityIdRequest, Response<List<GetAllTownsByCityIdResponse>>>
{
    public Task<Response<List<GetAllTownsByCityIdResponse>>> Handle(GetAllTownsByCityIdRequest request, CancellationToken cancellationToken)
    {
        var townsSpecification = new GetTownsByCityIdSpecification(request.CityId);
        var towns = townRepository.GetAll(townsSpecification);
        
        var result = mapper.Map<List<GetAllTownsByCityIdResponse>>(towns);
        var response = new Response<List<GetAllTownsByCityIdResponse>>(result);

        return Task.FromResult(response);
    }
}