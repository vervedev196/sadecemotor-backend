using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.API.Extensions;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAds.GetAll;

public class GetFavoriteClassifiedAdsByListIdResponseMapping : Profile
{
    public GetFavoriteClassifiedAdsByListIdResponseMapping()
    {
        CreateMap<ClassifiedAd, GetFavoriteClassifiedAdsByListIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdId))
            .ForMember(dest => dest.ImageUrl, opt =>
            {
                opt.Condition(src => src.Media.Any(m => m.IsCover));
                opt.MapFrom(src => src.Media.FirstOrDefault(f => f.IsCover).Url.ToAbsoluteUrl());
            })
            .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.City.Name))
            .ForMember(dest => dest.Metadata, opt => opt.MapFrom(src => src.Metadata))
            .ForMember(dest => dest.ShareUrl, opt => opt.MapFrom(src => ShareUrlExtensions.GetClassifiedAdDetailShareUrl(src.Slug, src.ClassifiedAdNumber)))
            .ReverseMap();
        
        CreateMap<Metadata, GetFavoriteClassifiedAdsMetadataModel>()
            .ForMember(dest => dest.MetadataTypeId, opt => opt.MapFrom(src => src.Type.MetadataTypeId))
            .ForMember(dest => dest.MetadataType, opt => opt.MapFrom(src => src.Type.Name))
            .ForMember(dest => dest.MetadataValue, opt => opt.MapFrom(src => src.Text ?? src.Value.Value))
            .ReverseMap();
    }
}