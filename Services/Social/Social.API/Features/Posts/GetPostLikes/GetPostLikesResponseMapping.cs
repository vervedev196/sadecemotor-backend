using AutoMapper;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Protos;
using Social.Data.Relational.Enums;

namespace Social.API.Features.Posts.GetPostLikes;

public class GetPostLikesResponseMapping : Profile
{
    public GetPostLikesResponseMapping()
    {
        CreateMap<MultipleAccountByIds, GetPostLikesResponse>()
            .ForMember(dest => dest.AccountId, opt => opt.MapFrom(src => Guid.Parse(src.AccountId)))
            .ForMember(dest => dest.AccountFullName, opt => opt.MapFrom(src => src.FirstName + " " + src.LastName))
            .ForMember(dest => dest.IsMyFriend, opt => opt.MapFrom(src => false))
            .ForMember(dest => dest.FriendshipStatus, opt => opt.MapFrom(src => FriendshipStatus.None))
            .ForMember(dest => dest.ProfilePictureUrl, opt => opt.MapFrom(src => src.ProfileImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}