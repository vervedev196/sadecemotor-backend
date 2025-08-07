using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.Brands.GetAll;

public class GetAllBrandsResponseMapping : Profile
{
    public GetAllBrandsResponseMapping()
    {
        CreateMap<Brand, GetAllBrandsResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BrandId))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => src.Slug));
    }
}