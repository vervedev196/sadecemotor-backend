using AutoMapper;
using SadeceMotor.Shared.Extensions;
using Social.Data.Relational.Entities;

namespace Social.API.Features.Communities.GetAllMembers;

public class GetAllCommunityMembersResponseMapping : Profile
{
    public GetAllCommunityMembersResponseMapping()
    {
        CreateMap<AccountCommunity, GetAllCommunityMembersResponse>()
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.AccountFullName))
            .ForMember(dest => dest.ProfilePhoto, opt => opt.MapFrom(src => src.ProfilePictureUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}