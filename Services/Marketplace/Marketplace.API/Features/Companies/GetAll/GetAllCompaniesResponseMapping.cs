using AutoMapper;
using Marketplace.Data.Relational.Entities;

namespace Marketplace.API.Features.Companies.GetAll;

public class GetAllCompaniesResponseMapping : Profile
{
    public GetAllCompaniesResponseMapping()
    {
        CreateMap<Company, GetAllCompaniesResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CompanyId))
            .ReverseMap();

        CreateMap<City, GetAllCompaniesResponseCity>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CityId))
            .ReverseMap();

        CreateMap<Town, GetAllCompaniesResponseTown>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.TownId))
            .ReverseMap();
    }
}