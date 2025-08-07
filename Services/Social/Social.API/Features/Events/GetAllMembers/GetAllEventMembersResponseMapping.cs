using AutoMapper;
using SadeceMotor.Shared.Extensions;
using Social.Data.Relational.Entities;

namespace Social.API.Features.Events.GetAllMembers;

public class GetAllEventMembersResponseMapping : Profile
{
    public GetAllEventMembersResponseMapping()
    {
        CreateMap<AccountEvent, GetAllEventMembersResponse>()
            .ForMember(dest => dest.ProfilePictureUrl, opt => opt.MapFrom(src => src.ProfilePictureUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}