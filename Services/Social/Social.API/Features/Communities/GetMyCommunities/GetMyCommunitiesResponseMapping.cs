using AutoMapper;
using Social.Data.Relational.Entities;

namespace Social.API.Features.Communities.GetMyCommunities;

public class GetMyCommunitiesResponseMapping : Profile
{
    public GetMyCommunitiesResponseMapping()
    {
        CreateMap<Community, GetMyCommunitiesResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CommunityId))
            .ForMember(dest => dest.CoverUrl, opt => opt.MapFrom(src => src.CoverImageUrl))
            .ReverseMap();
    }
}