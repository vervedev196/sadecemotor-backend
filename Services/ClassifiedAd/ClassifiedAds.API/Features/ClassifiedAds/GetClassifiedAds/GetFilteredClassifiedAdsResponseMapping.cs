using AutoMapper;
using ClassifiedAds.Data.ElasticSearch.Entities;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.ValueObjects;
using SadeceMotor.Shared.Extensions;
using Category = ClassifiedAds.Data.Relational.Entities.Category;
using City = ClassifiedAds.Data.Relational.Entities.City;
using ClassifiedAd = ClassifiedAds.Data.Relational.Entities.ClassifiedAd;
using Metadata = ClassifiedAds.Data.Relational.Entities.Metadata;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetClassifiedAds;

public class GetClassifiedAdsResponseMapping : Profile
{
    public GetClassifiedAdsResponseMapping()
    {
        CreateMap<ClassifiedAd, ClassifiedAdsResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdId))
            .ForMember(dest => dest.AccountId, opt => opt.MapFrom(src => src.CustomerId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.GetCoverImageUrl()))
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City))
            .ForMember(dest => dest.Metadata,
                opt => opt.MapFrom(src => src.Metadata.OrderBy(o => o.Type.MetadataTypeConfig.Order)))
            .ForMember(dest => dest.AcceleratePlaces,
                opt => opt.MapFrom(src =>
                    src.AdAcceleratePackages.Where(w => w.EndDate >= DateTime.UtcNow && w.Status == ClassifiedAdAcceleratePackageStatus.Active).Select(s => s.AcceleratePlace)
                        .ToList()))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => $"{src.Slug}-{src.ClassifiedAdNumber}"))
            .ReverseMap();

        CreateMap<Metadata, GetFilteredClassifiedAdsMetadata>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MetadataId))
            .ForMember(dest => dest.MetadataType, opt => opt.MapFrom(src => src.Type.Name))
            .ForMember(dest => dest.MetadataValue, opt => opt.MapFrom(src => src.Text ?? src.Value.Value))
            .ReverseMap();


        CreateMap<City, GetFilteredClassifiedAdsCity>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CityId))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ReverseMap();

        CreateMap<City, FiltersCityModel>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CityId))
            .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.LastListingDate, opt => opt.MapFrom(src => src.LastClassifiedAdDate))
            .ReverseMap();


        CreateMap<Category, FilterCategoryModel>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CategoryId))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => src.Slug))
            .ForMember(dest => dest.ChildCategories, opt => opt.MapFrom(src => src.ChildCategories))
            .ForMember(dest => dest.LastListingDate, opt => opt.MapFrom(src => src.LastClassifiedAdDate))
            .ReverseMap();

        CreateMap<MetadataForm, FiltersMeta>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MetadataFormId))
            .ForMember(dest => dest.TypeId, opt => opt.MapFrom(src => src.MetadataTypeId))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.MetadataType.Name))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => src.MetadataType.Name.GenerateSlug()))
            .ForMember(dest => dest.Suffix, opt => opt.MapFrom(src => src.MetadataType.Suffix))
            .ForMember(dest => dest.Values,
                opt => opt.MapFrom(src => src.MetadataType.MetadataValues.OrderBy(o => o.Order)))
            .ReverseMap();

        CreateMap<MetadataValue, FiltersValueModel>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MetadataValueId))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => src.Value.GenerateSlug()))
            .ReverseMap();

        CreateMap<Data.ElasticSearch.Entities.ClassifiedAd, ClassifiedAdsResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.AccountId, opt => opt.MapFrom(src => src.CustomerId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.GetCoverImageUrl()))
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City))
            .ForMember(dest => dest.Metadata, opt => opt.MapFrom(src => src.FeaturedMetadata))
            .ForMember(dest => dest.FilterSlug, opt => opt.MapFrom(src => src.Slug))
            .ForMember(dest => dest.AcceleratePlaces,
                opt => opt.MapFrom(src =>
                    src.AcceleratePackages.Where(w => w.EndDate >= DateTime.UtcNow && w.Status == ElasticAcceleratePackageStatus.Active).Select(s => s.AcceleratePlace)
                        .ToList()))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => $"{src.Slug}"))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => new Money(src.Price)))
            .ReverseMap();

        CreateMap<Data.ElasticSearch.Entities.Metadata, GetFilteredClassifiedAdsMetadata>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.MetadataType, opt => opt.MapFrom(src => src.MetadataType))
            .ForMember(dest => dest.MetadataValue,
                opt => opt.MapFrom(src => $"{src.Text ?? src.MetadataValue} {src.Suffix ?? ""}"))
            .ReverseMap();


        CreateMap<Data.ElasticSearch.Entities.Category, FilterCategoryModel>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            //.ForMember(dest => dest.ChildCategories, opt => opt.MapFrom(src => src.ChildCategories))
            .ReverseMap();

        CreateMap<Data.ElasticSearch.Entities.City, GetFilteredClassifiedAdsCity>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ReverseMap();

        CreateMap<Data.ElasticSearch.Entities.City, FiltersCityModel>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Name))
            .ReverseMap();
    }
}