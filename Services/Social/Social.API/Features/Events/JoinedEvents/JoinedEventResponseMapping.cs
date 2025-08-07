using AutoMapper;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Events.JoinedEvents;

public class JoinedEventResponseMapping : Profile
{
    public JoinedEventResponseMapping()
    {
        CreateMap<Event, JoinedEventResponse>()
            .ReverseMap();
    }
}