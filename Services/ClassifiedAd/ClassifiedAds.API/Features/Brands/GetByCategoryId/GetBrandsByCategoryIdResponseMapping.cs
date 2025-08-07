using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.Brands.GetByCategoryId;

public class GetBrandsByCategoryIdResponseMapping : Profile
{
    public GetBrandsByCategoryIdResponseMapping()
    {
        CreateMap<Brand, GetBrandsByCategoryIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BrandId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => $"{src.Slug}-{src.Category.Slug}".ToLower()))
            .ReverseMap();
    }
}