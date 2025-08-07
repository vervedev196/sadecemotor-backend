using AutoMapper;
using Social.Data.Relational.Entities;

namespace Social.API.Features.Events.GetComplainedEvents;

public class GetComplainedEventsResponseMapping : Profile
{
    public GetComplainedEventsResponseMapping()
    {
        CreateMap<EventComplain, GetComplainedEventsResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.EventComplainId))
            .ForMember(dest => dest.ComplaintDate, opt => opt.MapFrom(src => src.CreatedUtc))
            .ReverseMap();
        
        CreateMap<Event, GetComplainedEventsResponseEvent>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.EventId))
            .ReverseMap();
    }
}