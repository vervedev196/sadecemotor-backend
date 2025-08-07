using MediatR;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.Aytemiz.GetCounties;

public class GetCountiesByCityCodeRequest : IRequest<Response<List<GetCountiesByCityCodeResponse>>>
{
    public string CityCode { get; set; }

    public GetCountiesByCityCodeRequest(string cityCode)
    {
        CityCode = cityCode;
    }
}