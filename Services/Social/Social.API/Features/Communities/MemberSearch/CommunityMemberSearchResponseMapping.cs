using AutoMapper;
using SadeceMotor.Shared.Extensions;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Communities.MemberSearch;

public class CommunityMemberSearchResponseMapping : Profile
{
    public CommunityMemberSearchResponseMapping()
    {
        CreateMap<ElasticAccountCommunity, CommunityMemberSearchResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AccountId))
            .ForMember(dest => dest.ProfilePictureUrl, opt => opt.MapFrom(src => src.ProfilePictureUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}