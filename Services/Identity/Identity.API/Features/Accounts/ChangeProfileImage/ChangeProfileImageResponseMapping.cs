using AutoMapper;
using Identity.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace Identity.API.Features.Accounts.ChangeProfileImage;

public class ChangeProfileImageResponseMapping : Profile 
{
    public ChangeProfileImageResponseMapping()
    {
        CreateMap<Account, ChangeProfileImageResponse>()
            .ForMember(dest => dest.ProfileImageUrl, opt => opt.MapFrom(m => m.ProfileImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}