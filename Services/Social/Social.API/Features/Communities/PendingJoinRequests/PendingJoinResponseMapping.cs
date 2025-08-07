using AutoMapper;
using SadeceMotor.Shared.Extensions;
using Social.Data.Relational.Entities;

namespace Social.API.Features.Communities.PendingJoinRequests;

public class PendingJoinResponseMapping : Profile
{
    public PendingJoinResponseMapping()
    {
        CreateMap<AccountCommunity, PendingJoinResponse>()
            .ForMember(dest => dest.ProfilePictureUrl, opt => opt.MapFrom(src => src.ProfilePictureUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}