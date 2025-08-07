using AutoMapper;
using Social.Data.Relational.Entities;

namespace Social.API.Features.Friendships.Create;

public class CreateFriendshipResponseMapping : Profile
{
    public CreateFriendshipResponseMapping()
    {
        CreateMap<Friendship, CreateFriendshipResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.FriendshipId))
            .ReverseMap();
    }
}