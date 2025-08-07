using AutoMapper;
using Identity.Data.ElasticSearch.Entities;
using SadeceMotor.Shared.Extensions;

namespace Identity.API.Features.BusinessAccounts.GetBusinessAccountsBySearchTerm;

public class GetBusinessAccountsBySearchTermResponseMapping : Profile
{
    public GetBusinessAccountsBySearchTermResponseMapping()
    {
        CreateMap<BusinessAccount, GetBusinessAccountsBySearchTermResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AccountId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ProfileImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
            .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
            .ForMember(dest => dest.AccountType, opt => opt.MapFrom(src => src.AccountType))
            .ForMember(dest => dest.AccountPackageName, opt => opt.MapFrom(src => string.Join("-", src.AccountPackages.Where(ap => ap.Status == ElasticAccountPackageStatusType.Active).Select(ap => ap.PackageName))))
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
            .ReverseMap();
    }
}