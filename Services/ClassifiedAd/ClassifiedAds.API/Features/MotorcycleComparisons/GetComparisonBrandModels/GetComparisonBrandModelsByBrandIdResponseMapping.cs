using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.MotorcycleComparisons.GetComparisonBrandModels;

public class GetComparisonBrandModelsByBrandIdResponseMapping : Profile
{
    public GetComparisonBrandModelsByBrandIdResponseMapping()
    {
        CreateMap<BrandModel, GetComparisonBrandModelsByBrandIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BrandModelId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => $"{src.Brand.Slug}-{src.Slug}-{src.Brand.Category.Slug}".ToLower()))
            .ReverseMap();
    }
}