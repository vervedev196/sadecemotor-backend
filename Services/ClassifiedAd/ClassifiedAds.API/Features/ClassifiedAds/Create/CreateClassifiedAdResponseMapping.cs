using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.API.Features.ClassifiedAds.Create;

namespace ClassifiedAds.API.Features.ClassifiedAds.Create;

public class CreateClassifiedAdResponseMapping : Profile
{
    public CreateClassifiedAdResponseMapping()
    {
        CreateMap<ClassifiedAd, CreateClassifiedAdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdId))
            .ReverseMap();
        
    }
}