using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.BrandModels.Search;

public class SearchBrandModelsResponseMapping : Profile
{
    public SearchBrandModelsResponseMapping()
    {
        CreateMap<BrandModel, SearchBrandModelsResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BrandModelId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.BrandName, opt => opt.MapFrom(src => src.Brand.Name))
            .ForMember(dest => dest.VehicleTypeName, opt => opt.MapFrom(src => src.VehicleType.Name))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => src.Slug))
            .ReverseMap();
    }
}