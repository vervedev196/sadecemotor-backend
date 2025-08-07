using AutoMapper;
using Marketplace.Data.Relational.Entities;

namespace Marketplace.API.Features.Towns.GetAllByCityId;

public class GetAllTownsByCityIdResponseMapping : Profile
{
    public GetAllTownsByCityIdResponseMapping()
    {
        CreateMap<Town, GetAllTownsByCityIdResponse>()
            .ForMember(response => response.Id, options => options.MapFrom(town => town.TownId))
            .ReverseMap();
    }
}