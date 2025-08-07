using AutoMapper;
using SadeceMotor.Shared.Extensions;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Feeds.Search;

public class SearchResponseMapping : Profile
{
    public SearchResponseMapping()
    {
        CreateMap<Post, SearchResponsePost>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.Content))
            .ReverseMap();
        
        CreateMap<Community, SearchResponseCommunity>()
            .ReverseMap();
        
        CreateMap<Event, SearchResponseEvent>()
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}