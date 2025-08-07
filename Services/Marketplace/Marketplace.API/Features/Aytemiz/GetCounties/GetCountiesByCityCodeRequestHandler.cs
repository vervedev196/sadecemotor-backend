using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services.Aytemiz;
using SadeceMotor.Shared.Services.Aytemiz.RequestModels;

namespace Marketplace.API.Features.Aytemiz.GetCounties;

public class GetCountiesByCityCodeRequestHandler(IAytemizCrmService aytemizCrmService,IMapper mapper)
    : IRequestHandler<GetCountiesByCityCodeRequest, Response<List<GetCountiesByCityCodeResponse>>>
{
    public async Task<Response<List<GetCountiesByCityCodeResponse>>> Handle(GetCountiesByCityCodeRequest request, CancellationToken cancellationToken)
    {
        var result = await aytemizCrmService.GetCityAndCountyList(new GetCityAndCountyListRequest());
        if (!result.Success)
        {
            return new Response<List<GetCountiesByCityCodeResponse>>();
        }

        var filtered = result.Data.CountyDetailList.Where(c => c.CityCode == request.CityCode).ToList();

        var response = mapper.Map<List<GetCountiesByCityCodeResponse>>(filtered);

        return new Response<List<GetCountiesByCityCodeResponse>>(response);
    }
}