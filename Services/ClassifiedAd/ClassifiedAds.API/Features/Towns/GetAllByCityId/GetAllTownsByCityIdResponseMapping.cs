using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.Towns.GetAllByCityId;

public class GetAllTownsByCityIdResponseMapping : Profile
{
    public GetAllTownsByCityIdResponseMapping()
    {
        CreateMap<Town, GetAllTownsByCityIdResponse>()
            .ForMember(response => response.Id, options => options.MapFrom(town => town.TownId))
            .ReverseMap();
    }
}