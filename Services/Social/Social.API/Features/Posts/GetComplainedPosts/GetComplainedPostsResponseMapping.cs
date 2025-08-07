using AutoMapper;
using Social.Data.Relational.Entities;

namespace Social.API.Features.Posts.GetComplainedPosts;

public class GetComplainedPostsResponseMapping : Profile
{
    public GetComplainedPostsResponseMapping()
    {
        CreateMap<PostComplain, GetComplainedPostsResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.PostComplainId))
            .ForMember(dest => dest.ComplaintDate, opt => opt.MapFrom(src => src.CreatedUtc))
            .ReverseMap();
        
        CreateMap<Post, GetComplainedCommunitiesResponsePost>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.PostId))
            .ForMember(dest => dest.PostDate, opt => opt.MapFrom(src => src.CreatedUtc))
            .ReverseMap();
    }
}