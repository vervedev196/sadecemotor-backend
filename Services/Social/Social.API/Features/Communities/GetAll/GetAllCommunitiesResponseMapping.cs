using AutoMapper;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;

namespace Social.API.Features.Communities.GetAll;

public class GetAllCommunitiesResponseMapping : Profile
{
    public GetAllCommunitiesResponseMapping()
    {
        CreateMap<Community, GetAllCommunitiesResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CommunityId))
            .ForMember(dest => dest.CoverUrl, opt => opt.MapFrom(src => src.CoverImageUrl))
            .ForMember(dest => dest.MembersCount, opt => opt.MapFrom(src => src.AccountCommunities.Count(p => p.AcceptanceStatus == CommunityAcceptanceType.Accepted)))
            .ReverseMap();
    }
}