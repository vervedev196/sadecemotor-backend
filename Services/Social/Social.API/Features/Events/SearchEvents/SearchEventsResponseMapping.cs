using AutoMapper;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Events.SearchEvents;

public class SearchEventsResponseMapping : Profile
{
    public SearchEventsResponseMapping()
    {
        CreateMap<Event, SearchEventsResponse>()
            .ReverseMap();
    }
}