using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.API.Extensions;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetByNumber;

public class GetByNumberResponseMapping : Profile
{
    public GetByNumberResponseMapping()
    {
        CreateMap<ClassifiedAd, GetByNumberResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdId))
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category))
            .ForMember(dest => dest.AccountId, opt => opt.MapFrom(src => src.CustomerId))
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City))
            .ForMember(dest => dest.Town, opt => opt.MapFrom(src => src.Town))
            .ForMember(dest => dest.Media, opt => opt.MapFrom(src => src.Media.OrderBy(o => !o.IsCover).OrderBy(o => o.Order)))
            .ForMember(dest => dest.Brand, opt => opt.MapFrom(src => src.Brand))
            .ForMember(dest => dest.Model, opt => opt.MapFrom(src => src.BrandModel))
            .ForMember(dest => dest.ShareUrl, opt => opt.MapFrom(src => ShareUrlExtensions.GetClassifiedAdDetailShareUrl(src.Slug, src.ClassifiedAdNumber)))
            .ForMember(dest => dest.Metadata, opt => opt.MapFrom(src => src.Metadata.Where(w => w.MetadataFormType == MetadataFormType.Detail)))
            .ForMember(dest => dest.AdditionalMetadata, opt => opt.MapFrom(src => src.Metadata.Where(w => w.MetadataFormType == MetadataFormType.AdditionalDetail)))
            .ForMember(dest => dest.PriceChange, opt => opt.MapFrom(src => src.ClassifiedAdPriceHistories))
            .ForMember(dest => dest.AcceleratePackages, opt => opt.MapFrom(src => src.AdAcceleratePackages))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => $"{src.Slug}-{src.ClassifiedAdNumber}"))
            .ReverseMap();
        
        CreateMap<Brand, GetByNumberResponseBrand>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BrandId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => $"{src.Slug}-{src.Category.Slug}"))
            .ReverseMap();
        
        CreateMap<BrandModel, GetByNumberResponseBrandModel>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BrandModelId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.VehicleType, opt => opt.MapFrom(src => src.VehicleType))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => $"{src.Brand.Slug}-{src.Slug}-{src.Brand.Category.Slug}"))
            .ReverseMap();

        CreateMap<VehicleType, GetByNumberResponseVehicleType>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.VehicleTypeId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
        
        CreateMap<Metadata, GetByNumberResponseMetadata>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MetadataId))
            .ForMember(dest => dest.MetadataType, opt => opt.MapFrom(src => src.Type.Name))
            .ForMember(dest => dest.MetadataValue, opt => opt.MapFrom(src => $"{src.Text ?? src.Value.Value} {src.Type.Suffix ?? ""}"))
            .ReverseMap();
        
        CreateMap<Category, GetByNumberResponseCategory>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CategoryId))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => src.Slug ))
            .ReverseMap();
        
        CreateMap<City, GetByNumberResponseCity>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CityId))
            .ReverseMap();
        
        CreateMap<Town, GetByNumberResponseTown>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.TownId))
            .ReverseMap();
        
        CreateMap<ClassifiedAdMedia, GetByNumberResponseMedia>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdMediaId))
            .ForMember(dest => dest.Url, opt => opt.MapFrom(src => src.Url.ToAbsoluteUrl()))
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.MediaType))
            .ReverseMap();
        
        CreateMap<ClassifiedAdPriceHistory, GetByNumberResponsePriceChange>()
            .ReverseMap();

        CreateMap<ClassifiedAdAcceleratePackage, GetByNumberResponseAcceleratePackage>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdAcceleratePackageId))
            .ForMember(dest => dest.ClassifiedAdAcceleratePackageName, opt => opt.MapFrom(src => src.AcceleratePackagePrice.AcceleratePackage.Name))
            .ReverseMap();
    }
}