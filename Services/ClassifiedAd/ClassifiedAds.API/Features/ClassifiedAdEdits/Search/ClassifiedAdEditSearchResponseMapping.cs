using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.ClassifiedAdEdits.Search;

public class ClassifiedAdEditSearchResponseMapping : Profile
{
    public ClassifiedAdEditSearchResponseMapping()
    {
        CreateMap<ClassifiedAdEdit, ClassifiedAdEditSearchResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdEditId))
            .ForMember(dest => dest.AccountId, opt => opt.MapFrom(src => src.ClassifiedAd.CustomerId))
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.ClassifiedAd.Title))
            .ForMember(dest => dest.ClassifiedAdNumber, opt => opt.MapFrom(src => src.ClassifiedAd.ClassifiedAdNumber))
            .ReverseMap();
    }
}