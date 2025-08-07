using AutoMapper;
using Social.Data.Relational.Entities;

namespace Social.API.Features.Posts.Share;

public class PostShareResponseMapping : Profile
{
    public PostShareResponseMapping()
    {
        CreateMap<Post, PostShareResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.PostId))
            .ReverseMap();
    }
}