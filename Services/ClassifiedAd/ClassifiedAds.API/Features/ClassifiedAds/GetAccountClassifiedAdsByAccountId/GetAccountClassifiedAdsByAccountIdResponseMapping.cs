using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetAccountClassifiedAdsByAccountId;

public class GetAccountClassifiedAdsByAccountIdResponseMapping : Profile
{
    public GetAccountClassifiedAdsByAccountIdResponseMapping()
    {
        CreateMap<ClassifiedAd, GetAccountClassifiedAdsByAccountIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdId))
            .ForMember(dest => dest.ImageUrl, opt =>
            {
                opt.Condition(src => src.Media.Any(m => m.IsCover));
                opt.MapFrom(src => src.Media.FirstOrDefault(f => f.IsCover).Url.ToAbsoluteUrl());
            })
            .ForMember(dest => dest.CategoryType, opt => opt.MapFrom(src => src.Category.CategoryType))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            .ForMember(dest => dest.Location, opt => opt.MapFrom(src => $"{src.City.Name}, {src.Town.Name}"))
            .ForMember(dest => dest.Metadata, opt => opt.MapFrom(src => src.Metadata))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => $"{src.Slug}-{src.ClassifiedAdNumber}"))
            .ReverseMap();
        
        CreateMap<Metadata, GetAccountClassifiedAdsByAccountIdMetadataModel>()
            .ForMember(dest => dest.MetadataTypeId, opt => opt.MapFrom(src => src.Type.MetadataTypeId))
            .ForMember(dest => dest.MetadataType, opt => opt.MapFrom(src => src.Type.Name))
            .ForMember(dest => dest.MetadataValue, opt => opt.MapFrom(src => src.Text ?? src.Value.Value))
            .ReverseMap();
    }
}