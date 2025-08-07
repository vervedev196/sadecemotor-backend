using AutoMapper;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Events.MyEvents;

public class MyEventsResponseMapping : Profile
{
    public MyEventsResponseMapping()
    {
        CreateMap<Event, MyEventsResponse>()
            .ReverseMap();
    }
}