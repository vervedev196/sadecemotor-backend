using AutoMapper;
using Social.Data.Relational.Entities;

namespace Social.API.Features.Communities.GetComplainedCommunities;

public class GetComplainedCommunitiesResponseMapping : Profile
{
    public GetComplainedCommunitiesResponseMapping()
    {
        CreateMap<CommunityComplain, GetComplainedCommunitiesResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CommunityComplainId))
            .ForMember(dest => dest.ComplaintDate, opt => opt.MapFrom(src => src.CreatedUtc))
            .ReverseMap();

        CreateMap<Community, GetComplainedCommunitiesResponseCommunity>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CommunityId))
            .ReverseMap();
    }
}