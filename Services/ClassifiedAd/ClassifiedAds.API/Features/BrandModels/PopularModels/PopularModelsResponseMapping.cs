using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.BrandModels.PopularModels;

public class PopularModelsResponseMapping : Profile
{
    public PopularModelsResponseMapping()
    {
        CreateMap<BrandModel, PopularModelsResponse>()
            .ForMember(x => x.BrandModelId, opt => opt.MapFrom(x => x.BrandModelId))
            .ForMember(x => x.BrandId, opt => opt.MapFrom(x => x.Brand.BrandId))
            .ForMember(x => x.Name, opt => opt.MapFrom(x => x.Name))
            .ForMember(x => x.ImageUrl, opt => opt.MapFrom(x => x.ImageUrl.ToAbsoluteUrl()))
            .ForMember(x => x.Slug, opt => opt.MapFrom(x => $"{x.Brand.Slug}-{x.Slug}-{x.Brand.Category.Slug}"))
            .ReverseMap();
    }
}