using AutoMapper;
using Social.Data.Relational.Entities;

namespace Social.API.Features.Communities.GetById;

public class GetCommunityByIdResponseMapping : Profile
{
    public GetCommunityByIdResponseMapping()
    {
        CreateMap<Community, GetCommunityByIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CommunityId))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedUtc))
            .ReverseMap();
    }
}