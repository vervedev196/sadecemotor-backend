using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetSimilarAds;

public class GetSimilarAdsResponseMapping : Profile 
{
    public GetSimilarAdsResponseMapping()
    {
        CreateMap<ClassifiedAd, GetSimilarAdsResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdId))
            .ForMember(dest => dest.ImageUrl, opt =>
            {
                opt.PreCondition(c => c.Media.Any(w => w.IsCover));
                opt.MapFrom(src => src.Media.FirstOrDefault(w => w.IsCover).Url.ToAbsoluteUrl());
            })
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => $"{src.Slug}-{src.ClassifiedAdNumber}"))
            .ForMember(dest => dest.Metadata, opt => opt.MapFrom(src => src.Metadata.Take(3)))
            .ForMember(dest => dest.AcceleratePlaces,
                opt => opt.MapFrom(src =>
                    src.AdAcceleratePackages.Where(w => w.EndDate <= DateTime.UtcNow).Select(s => s.AcceleratePlace)
                        .ToList()))
            .ReverseMap();
        
        CreateMap<Metadata, GetSimilarAdsMetadata>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MetadataId))
            .ForMember(dest => dest.MetadataType, opt => opt.MapFrom(src => src.Type.Name))
            .ForMember(dest => dest.MetadataValue, opt => opt.MapFrom(src => src.Text ?? src.Value.Value))
            .ReverseMap();
        
        CreateMap<City, GetSimilarAdsCity>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CityId))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ReverseMap();
    }
}