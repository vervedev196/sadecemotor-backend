using AutoMapper;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Events.GetPopularEvents;

public class GetPopularEventsResponseMapping : Profile
{
    public GetPopularEventsResponseMapping()
    {
        CreateMap<Event, GetPopularEventsResponse>()
            .ReverseMap();
    }
}