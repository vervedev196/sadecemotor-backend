using AutoMapper;
using Identity.Data.ElasticSearch.Entities;
using SadeceMotor.Shared.Extensions;

namespace Identity.API.Features.Accounts.GetAll;

public class GetAllAccountsResponseMapping : Profile
{
    public GetAllAccountsResponseMapping()
    {
        CreateMap<Account, GetAllAccountsResponse>()
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ProfileImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.MembershipDate, opt => opt.MapFrom(src => src.CreatedUtc))
            .ForMember(dest => dest.AccountPackageName, opt => opt.MapFrom(src => string.Join("-", src.AccountPackages.Where(ap => ap.Status == ElasticAccountPackageStatusType.Active).Select(ap => ap.PackageName))))
            .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Phone))
            .ReverseMap();
    }
}