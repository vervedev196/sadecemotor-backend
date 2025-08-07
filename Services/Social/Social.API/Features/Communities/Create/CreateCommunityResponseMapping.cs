using AutoMapper;
using Social.Data.Relational.Entities;

namespace Social.API.Features.Communities.Create;

public class CreateCommunityResponseMapping : Profile
{
    public CreateCommunityResponseMapping()
    {
        CreateMap<Community, CreateCommunityResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CommunityId))
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.PrivacyType))
            .ReverseMap();
    }
}