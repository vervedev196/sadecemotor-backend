using AutoMapper;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;

namespace Social.API.Features.Communities.Recommended;

public class RecommendedCommunityResponseMapping : Profile
{
    public RecommendedCommunityResponseMapping()
    {
        CreateMap<Community, RecommendedCommunityResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CommunityId))
            .ForMember(dest => dest.CoverUrl, opt => opt.MapFrom(src => src.CoverImageUrl))
            .ForMember(dest => dest.MembersCount, opt => opt.MapFrom(src => src.AccountCommunities.Count(p => p.AcceptanceStatus == CommunityAcceptanceType.Accepted)))
            .ReverseMap();
    }
}