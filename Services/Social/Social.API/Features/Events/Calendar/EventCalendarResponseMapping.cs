using AutoMapper;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Events.Calendar;

public class EventCalendarResponseMapping : Profile
{
    public EventCalendarResponseMapping()
    {
        CreateMap<Event, EventCalendarResponse>()
            .ReverseMap();
    }
}