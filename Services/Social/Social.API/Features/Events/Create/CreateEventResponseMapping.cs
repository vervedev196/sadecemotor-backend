using AutoMapper;
using Social.Data.Relational.Entities;

namespace Social.API.Features.Events.Create;

public class CreateEventResponseMapping : Profile
{
    public CreateEventResponseMapping()
    {
        CreateMap<Event, CreateEventResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.EventId))
            .ReverseMap();
    }
}