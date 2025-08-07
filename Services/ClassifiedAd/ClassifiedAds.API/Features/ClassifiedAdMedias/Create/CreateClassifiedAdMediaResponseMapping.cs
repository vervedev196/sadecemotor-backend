using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.ClassifiedAdMedias.Create;

public class CreateClassifiedAdMediaResponseMapping : Profile
{
    public CreateClassifiedAdMediaResponseMapping()
    {
        CreateMap<ClassifiedAdMedia, CreateClassifiedAdMediaResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdMediaId))
            .ForMember(dest => dest.Url, opt => opt.MapFrom(src => src.Url.ToAbsoluteUrl()))
            .ForMember(dest => dest.OriginalUrl, opt => opt.MapFrom(src => src.OriginalUrl.ToAbsoluteUrl()))
            .ReverseMap();

        CreateMap<ClassifiedAdEditMedia, CreateClassifiedAdMediaResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdMediaId))
            .ForMember(dest => dest.Url, opt => opt.MapFrom(src => src.Url.ToAbsoluteUrl()))
            .ForMember(dest => dest.OriginalUrl, opt => opt.MapFrom(src => src.OriginalUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}