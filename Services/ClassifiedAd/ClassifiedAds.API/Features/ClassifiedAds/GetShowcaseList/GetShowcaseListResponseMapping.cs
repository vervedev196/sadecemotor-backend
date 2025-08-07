using AutoMapper;
using ClassifiedAds.API.Features.ClassifiedAds.GetClassifiedAds;
using ClassifiedAds.Data.ElasticSearch.Entities;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.ValueObjects;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetShowcaseList;

public class GetShowcaseListResponseMapping : Profile
{
    public GetShowcaseListResponseMapping()
    {
        /*CreateMap<ClassifiedAd, GetShowcaseListResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdId))
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City))
            .ForMember(dest => dest.ImageUrl, opt =>
            {
                opt.PreCondition(c => c.Media.Any(w => w.IsCover));
                opt.MapFrom(src => src.Media.FirstOrDefault(w => w.IsCover).Url.ToAbsoluteUrl());
            })
            .ForMember(dest => dest.Metadata, opt => opt.MapFrom(src => src.Metadata))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => $"{src.Slug}-{src.ClassifiedAdNumber}"))
            .ForMember(dest => dest.AcceleratePlaces,
                opt => opt.MapFrom(src =>
                    src.AdAcceleratePackages.Where(w => w.EndDate >= DateTime.UtcNow).Select(s => s.AcceleratePlace)
                        .ToList()))
            .ReverseMap();

        CreateMap<Metadata, GetShowcaseListResponseMetadata>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MetadataId))
            .ForMember(dest => dest.MetadataType, opt => opt.MapFrom(src => src.Type.Name))
            .ForMember(dest => dest.MetadataValue, opt => opt.MapFrom(src => src.Text ?? src.Value.Value))
            .ReverseMap();


        CreateMap<City, GetShowcaseListResponseCity>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CityId))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ReverseMap();*/
        
        
        CreateMap<Data.ElasticSearch.Entities.ClassifiedAd, GetShowcaseListResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.GetCoverImageUrl()))
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City))
            .ForMember(dest => dest.Metadata, opt => opt.MapFrom(src => src.FeaturedMetadata))
            .ForMember(dest => dest.AcceleratePlaces,
                opt => opt.MapFrom(src =>
                    src.AcceleratePackages.Where(w => w.EndDate >= DateTime.UtcNow && w.Status == ElasticAcceleratePackageStatus.Active).Select(s => s.AcceleratePlace)
                        .ToList()))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => $"{src.Slug}"))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => new Money(src.Price)))
            .ReverseMap();
        
        CreateMap<Data.ElasticSearch.Entities.Metadata, GetShowcaseListResponseMetadata>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.MetadataType, opt => opt.MapFrom(src => src.MetadataType))
            .ForMember(dest => dest.MetadataValue, opt => opt.MapFrom(src => $"{src.Text ?? src.MetadataValue} {src.Suffix ?? ""}"))
            .ReverseMap();
        
        CreateMap<Data.ElasticSearch.Entities.City, GetShowcaseListResponseCity>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ReverseMap();
    }
}