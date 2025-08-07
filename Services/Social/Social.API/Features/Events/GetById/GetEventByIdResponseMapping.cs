using AutoMapper;
using SadeceMotor.Shared.Extensions;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Events.GetById;

public class GetEventByIdResponseMapping : Profile
{
    public GetEventByIdResponseMapping()
    {
        CreateMap<Event, GetEventByIdResponse>()
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}