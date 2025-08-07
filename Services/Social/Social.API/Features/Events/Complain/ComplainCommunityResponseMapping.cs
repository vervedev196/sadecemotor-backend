using AutoMapper;
using Social.Data.Relational.Entities;

namespace Social.API.Features.Events.Complain;

public class ComplainCommunityResponseMapping : Profile
{
    public ComplainCommunityResponseMapping()
    {
        CreateMap<EventComplain, ComplainEventResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.EventComplainId))
            .ReverseMap();
    }
}