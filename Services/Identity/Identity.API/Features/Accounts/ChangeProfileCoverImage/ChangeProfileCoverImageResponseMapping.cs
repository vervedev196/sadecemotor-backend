using AutoMapper;
using Identity.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace Identity.API.Features.Accounts.ChangeProfileCoverImage;

public class ChangeProfileCoverImageResponseMapping : Profile 
{
    public ChangeProfileCoverImageResponseMapping()
    {
        CreateMap<Account, ChangeProfileCoverImageResponse>()
            .ForMember(dest => dest.ProfileCoverImageUrl, opt => opt.MapFrom(m => m.ProfileCoverImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}