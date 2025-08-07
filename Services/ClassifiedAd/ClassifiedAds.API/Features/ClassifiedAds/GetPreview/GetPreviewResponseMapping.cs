using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetPreview;

public class GetPreviewResponseMapping : Profile
{
    public GetPreviewResponseMapping()
    {
        CreateMap<ClassifiedAd, GetPreviewResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdId))
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category))
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City))
            .ForMember(dest => dest.Town, opt => opt.MapFrom(src => src.Town))
            .ForMember(dest => dest.Media, opt => opt.MapFrom(src => src.Media))
            .ForMember(dest => dest.Brand, opt => opt.MapFrom(src => src.Brand))
            .ForMember(dest => dest.Model, opt => opt.MapFrom(src => src.BrandModel))
            .ForMember(dest => dest.Metadata, opt => opt.MapFrom(src => src.Metadata.Where(w => w.MetadataFormType == MetadataFormType.Detail)))
            .ForMember(dest => dest.AdditionalMetadata, opt => opt.MapFrom(src => src.Metadata.Where(w => w.MetadataFormType == MetadataFormType.AdditionalDetail)))
            .ReverseMap();
        
        CreateMap<Brand, GetPreviewResponseBrand>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BrandId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
        
        CreateMap<BrandModel, GetPreviewResponseBrandModel>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BrandModelId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl))
            .ForMember(dest => dest.VehicleType, opt => opt.MapFrom(src => src.VehicleType))
            .ReverseMap();

        CreateMap<VehicleType, GetPreviewResponseVehicleType>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.VehicleTypeId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl))
            .ReverseMap();
        
        CreateMap<Metadata, GetPreviewResponseMetadata>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MetadataId))
            .ForMember(dest => dest.MetadataType, opt => opt.MapFrom(src => src.Type.Name))
            .ForMember(dest => dest.MetadataValue, opt => opt.MapFrom(src => src.Value.Value))
            .ReverseMap();
        
        CreateMap<Category, GetPreviewResponseCategory>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CategoryId))
            .ForMember(dest => dest.MainCategoryId, opt => opt.MapFrom(src => src.ParentCategoryId ?? src.CategoryId))
            .ReverseMap();
        
        CreateMap<City, GetPreviewResponseCity>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CityId))
            .ReverseMap();
        
        CreateMap<Town, GetPreviewResponseTown>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.TownId))
            .ReverseMap();
        
        CreateMap<ClassifiedAdMedia, GetPreviewResponseMedia>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdMediaId))
            .ForMember(dest => dest.Url, opt => opt.MapFrom(src => src.Url.ToAbsoluteUrl()))
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.MediaType))
            .ReverseMap();
    }
}