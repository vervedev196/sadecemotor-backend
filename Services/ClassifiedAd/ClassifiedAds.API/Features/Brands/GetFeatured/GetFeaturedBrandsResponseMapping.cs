using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.Brands.GetFeatured;

public class GetFeaturedBrandsResponseMapping : Profile
{
    public GetFeaturedBrandsResponseMapping()
    {
        CreateMap<Brand, GetFeaturedBrandsResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BrandId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => $"{src.Slug}-{src.Category.Slug}" ))
            .ReverseMap();
    }
}