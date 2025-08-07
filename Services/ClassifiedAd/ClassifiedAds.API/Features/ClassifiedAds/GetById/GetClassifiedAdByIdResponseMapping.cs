using AutoMapper;
using ClassifiedAds.API.Extensions;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetById;

public class GetClassifiedAdByIdResponseMapping : Profile
{
    public GetClassifiedAdByIdResponseMapping()
    {
        CreateMap<ClassifiedAd, GetClassifiedAdByIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdId))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedUtc))
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category))
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City))
            .ForMember(dest => dest.Town, opt => opt.MapFrom(src => src.Town))
            .ForMember(dest => dest.Media, opt => opt.MapFrom(src => src.Media))
            .ForMember(dest => dest.Brand, opt => opt.MapFrom(src => src.Brand))
            .ForMember(dest => dest.Model, opt => opt.MapFrom(src => src.BrandModel))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => $"{src.Slug}-{src.ClassifiedAdNumber}"))
            .ForMember(dest => dest.ShareUrl, opt => opt.MapFrom(src => ShareUrlExtensions.GetClassifiedAdDetailShareUrl(src.Slug, src.ClassifiedAdNumber)))
            .ForMember(dest => dest.Metadata, opt => opt.MapFrom(src => src.Metadata.Where(w => w.MetadataFormType == MetadataFormType.Detail)))
            .ForMember(dest => dest.AdditionalMetadata, opt => opt.MapFrom(src => src.Metadata.Where(w => w.MetadataFormType == MetadataFormType.AdditionalDetail)))
            .ForMember(dest => dest.PriceChange, opt => opt.MapFrom(src => src.ClassifiedAdPriceHistories))
            .ForMember(dest => dest.AcceleratePackages, opt => opt.MapFrom(src => src.AdAcceleratePackages.Where(w => w.EndDate >= DateTime.UtcNow && w.Status == ClassifiedAdAcceleratePackageStatus.Active)))
            .ForMember(dest => dest.RemainingDayCount, opt => opt.MapFrom(src => src.PublicationEndDate != null ? (src.PublicationEndDate - DateTime.UtcNow).Value.Days : null as int?))
            .ReverseMap();

        CreateMap<Brand, GetClassifiedAdByIdResponseBrand>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BrandId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();

        CreateMap<BrandModel, GetClassifiedAdByIdResponseBrandModel>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BrandModelId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.VehicleType, opt => opt.MapFrom(src => src.VehicleType))
            .ReverseMap();

        CreateMap<VehicleType, GetClassifiedAdByIdResponseVehicleType>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.VehicleTypeId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();

        CreateMap<Metadata, GetClassifiedAdByIdResponseMetadata>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MetadataId))
            .ForMember(dest => dest.MetadataType, opt => opt.MapFrom(src => src.Type.Name))
            .ForMember(dest => dest.MetadataValue, opt => opt.MapFrom(src => src.Value.Value))
            .ReverseMap();

        CreateMap<Category, GetClassifiedAdByIdResponseCategory>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CategoryId))
            .ForMember(dest => dest.ParentCategory, opt => opt.MapFrom(src => src.ParentCategory))
            .ReverseMap();

        CreateMap<City, GetClassifiedAdByIdResponseCity>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CityId))
            .ReverseMap();

        CreateMap<Town, GetClassifiedAdByIdResponseTown>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.TownId))
            .ReverseMap();

        CreateMap<ClassifiedAdMedia, GetClassifiedAdByIdResponseMedia>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdMediaId))
            .ForMember(dest => dest.Url, opt => opt.MapFrom(src => src.Url.ToAbsoluteUrl()))
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.MediaType))
            .ReverseMap();

        CreateMap<ClassifiedAdPriceHistory, GetClassifiedAdByIdResponsePriceChange>()
            .ReverseMap();

        CreateMap<ClassifiedAdAcceleratePackage, GetClassifiedAdByIdResponseAcceleratePackage>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdAcceleratePackageId))
            .ForMember(dest => dest.ClassifiedAdAcceleratePackageName, opt => opt.MapFrom(src => src.AcceleratePackagePrice.AcceleratePackage.Name))
            .ReverseMap();
    }
}