using AutoMapper;
using Marketplace.Data.Relational.Entities;

namespace Marketplace.API.Features.Companies.Create;

public class CreateCompanyResponseMapping : Profile
{
    public CreateCompanyResponseMapping()
    {
        CreateMap<Company, CreateCompanyResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CompanyId))
            .ReverseMap();

        CreateMap<City, CreateCompanyResponseCity>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CityId))
            .ReverseMap();

        CreateMap<Town, CreateCompanyResponseTown>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.TownId))
            .ReverseMap();
    }
}