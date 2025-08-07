using AutoMapper;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Events.GetAll;

public class GetAllEventsResponseMapping : Profile
{
    public GetAllEventsResponseMapping()
    {
        CreateMap<Event, GetAllEventsResponse>()
            .ReverseMap();
    }
}