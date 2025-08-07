using AutoMapper;
using Social.Data.Relational.Entities;

namespace Social.API.Features.Posts.Complain;

public class PostComplainResponseMapping : Profile
{
    public PostComplainResponseMapping()
    {
        CreateMap<PostComplain, PostComplainResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.PostComplainId))
            .ReverseMap();
    }
}