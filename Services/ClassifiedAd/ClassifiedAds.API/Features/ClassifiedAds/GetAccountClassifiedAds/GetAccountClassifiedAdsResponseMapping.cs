using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetAccountClassifiedAds;

public class GetAccountClassifiedAdsResponseMapping : Profile
{
    public GetAccountClassifiedAdsResponseMapping()
    {
        CreateMap<ClassifiedAd, GetAccountClassifiedAdsResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdId))
            .ForMember(dest => dest.ImageUrl, opt =>
            {
                opt.Condition(src => src.Media.Any(m => m.IsCover));
                opt.MapFrom(src => src.Media.FirstOrDefault(f => f.IsCover).Url.ToAbsoluteUrl());
            })
            .ForMember(dest => dest.CategoryType, opt => opt.MapFrom(src => src.Category.CategoryType))
            .ForMember(dest => dest.HasEditReview, opt => opt.MapFrom(src => src.ClassifiedAdEdit.Any(c => c.ChangeStatusType == ClassifiedAdChangeStatusType.WaitingForReview)))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            .ForMember(dest => dest.Location, opt => opt.MapFrom(src => $"{src.City.Name}, {src.Town.Name}"))
            .ForMember(dest => dest.PublicationDate, opt => opt.MapFrom(src => src.ApprovedAt))
            .ForMember(dest => dest.PublicationEndDate, opt =>
            {
                opt.MapFrom(src => src.PublicationEndDate);
            })
            
            .ForMember(dest => dest.Metadata, opt => opt.MapFrom(src => src.Metadata))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => $"{src.Slug}-{src.ClassifiedAdNumber}"))
            .ReverseMap();
        
        CreateMap<Metadata, GetAccountClassifiedAdMetadataModel>()
            .ForMember(dest => dest.MetadataTypeId, opt => opt.MapFrom(src => src.Type.MetadataTypeId))
            .ForMember(dest => dest.MetadataType, opt => opt.MapFrom(src => src.Type.Name))
            .ForMember(dest => dest.MetadataValue, opt => opt.MapFrom(src => src.Text ?? src.Value.Value))
            .ReverseMap();
    }
}