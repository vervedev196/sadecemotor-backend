using MediatR;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services.Aytemiz;
using SadeceMotor.Shared.Services.Aytemiz.RequestModels;

namespace Marketplace.API.Features.Aytemiz.GetCities;

public class GetCitiesRequestHandler(IAytemizCrmService aytemizCrmService)
    : IRequestHandler<GetCitiesRequest, Response<List<GetCitiesResponse>>>
{
    public async Task<Response<List<GetCitiesResponse>>> Handle(GetCitiesRequest request, CancellationToken cancellationToken)
    {
        var result = await aytemizCrmService.GetCityAndCountyList(new GetCityAndCountyListRequest());
        if (!result.Success)
        {
            return new Response<List<GetCitiesResponse>>();
        }

        var response = result.Data?.CountyDetailList.Select(c => new GetCitiesResponse
        {
            CityCode = c.CityCode,
            CityName = c.CityName
        }).DistinctBy(c=>c.CityCode).ToList();

        return new Response<List<GetCitiesResponse>>(response);
    }
}