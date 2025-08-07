using AutoMapper;
using SadeceMotor.Shared.Extensions;
using Social.Data.Relational.Entities;

namespace Social.API.Features.Friendships.PendingRequests;

public class GetPendingFriendshipResponseMapping : Profile
{
    public GetPendingFriendshipResponseMapping()
    {
        CreateMap<Friendship, GetPendingFriendshipResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.FromAccountId))
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FromFullName))
            .ForMember(dest => dest.ProfilePicture, opt => opt.MapFrom(src => src.FromProfilePicture.ToAbsoluteUrl()))
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.FromUserName))
            .ReverseMap();
    }
}