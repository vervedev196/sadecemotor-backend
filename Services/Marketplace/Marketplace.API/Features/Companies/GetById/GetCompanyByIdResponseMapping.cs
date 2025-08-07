using AutoMapper;
using Marketplace.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace Marketplace.API.Features.Companies.GetById;

public class GetCompanyByIdResponseMapping : Profile
{
    public GetCompanyByIdResponseMapping()
    {
        CreateMap<Company, GetCompanyByIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CompanyId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.ImageUrl) ? src.ImageUrl.ToAbsoluteUrl() : src.ImageUrl))
            .ReverseMap();

        CreateMap<City, GetCompanyByIdResponseCity>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CityId))
            .ReverseMap();

        CreateMap<Town, GetCompanyByIdResponseTown>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.TownId))
            .ReverseMap();
    }
}