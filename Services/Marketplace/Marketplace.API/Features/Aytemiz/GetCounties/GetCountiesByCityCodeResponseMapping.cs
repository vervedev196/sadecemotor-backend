using AutoMapper;
using SadeceMotor.Shared.Services.Aytemiz.ResponseModels;

namespace Marketplace.API.Features.Aytemiz.GetCounties;

public class GetCountiesByCityCodeResponseMapping : Profile
{
    public GetCountiesByCityCodeResponseMapping()
    {
        CreateMap<CountyDetailList, GetCountiesByCityCodeResponse>();
    }
}