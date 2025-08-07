using AutoMapper;
using SadeceMotor.Shared.Extensions;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Events.MemberSearch;

public class EventMemberSearchResponseMapping : Profile
{
    public EventMemberSearchResponseMapping()
    {
        CreateMap<AccountEvent, EventMemberSearchResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AccountId))
            .ForMember(dest => dest.ProfilePicture, opt => opt.MapFrom(src => src.ProfilePicture.ToAbsoluteUrl()))
            .ReverseMap();
    }
}