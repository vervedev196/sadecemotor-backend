using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.Brands.GetById;

public class GetBrandByIdResponseMapping : Profile
{
    public GetBrandByIdResponseMapping()
    {
        CreateMap<Brand, GetBrandByIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BrandId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.Models, opt => opt.MapFrom(src => src.Models))
            .ReverseMap();
        
        CreateMap<BrandModel, GetBrandByIdModel>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BrandModelId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}