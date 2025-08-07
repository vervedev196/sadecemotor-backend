using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.External.CreateClassifiedAd;

public class ExternalCreateClassifiedAdResponseMapping : Profile
{
    public ExternalCreateClassifiedAdResponseMapping()
    {
        CreateMap<ClassifiedAd, ExternalCreateClassifiedAdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdId))
            .ReverseMap();
    }
}