using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.External.CreateClassifiedAdMedias
{
    public class ExternalCreateClassifiedAdMediasResponseMapping : Profile
    {
        public ExternalCreateClassifiedAdMediasResponseMapping()
        {
            CreateMap<ClassifiedAdMedia, ExternalCreateClassifiedAdMediasResponse>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdMediaId))
                .ForMember(dest => dest.Url, opt => opt.MapFrom(src => src.Url.ToAbsoluteUrl()))
                .ReverseMap();
        }
    }
}