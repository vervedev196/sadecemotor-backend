using AutoMapper;
using Marketplace.Data.Relational.Entities;

namespace Marketplace.API.Features.Cities.GetAll;

public class GetAllCitiesResponseMapping : Profile
{
    public GetAllCitiesResponseMapping()
    {
        CreateMap<City, GetAllCitiesResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CityId))
            .ReverseMap();
    }
}