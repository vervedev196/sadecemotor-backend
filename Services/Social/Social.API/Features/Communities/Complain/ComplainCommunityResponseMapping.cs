using AutoMapper;
using Social.Data.Relational.Entities;

namespace Social.API.Features.Communities.Complain;

public class ComplainCommunityResponseMapping : Profile
{
    public ComplainCommunityResponseMapping()
    {
        CreateMap<CommunityComplain, ComplainCommunityResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CommunityComplainId))
            .ReverseMap();
    }
}