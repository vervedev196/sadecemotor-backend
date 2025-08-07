using AutoMapper;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Enums;
using SadeceMotor.Shared.Extensions;

namespace Identity.API.Features.BusinessAccounts.GetById;

public class GetBusinessAccountByIdResponseMapping : Profile
{
    public GetBusinessAccountByIdResponseMapping()
    {
        CreateMap<BusinessAccount, GetBusinessAccountByIdResponse>()
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.Account.FirstName))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.Account.LastName))
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Account.UserName))
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BusinessAccountId))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedUtc))
            .ForMember(dest => dest.StoreLogoUrl, opt =>
            {
                opt.Condition(src => !string.IsNullOrEmpty(src.StoreLogoUrl));
                opt.MapFrom(src => src.StoreLogoUrl.ToAbsoluteUrl());
            })
            .ForMember(dest => dest.TaxCertificateUrl, opt => opt.MapFrom(src => src.TaxCertificateUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.ComplianceCertificateUrl, opt => opt.MapFrom(src => src.ComplianceCertificateUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.AuthorizedSignaturesUrl, opt => opt.MapFrom(src => src.AuthorizedSignaturesUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.AccountPackageName, opt => opt.MapFrom(src => string.Join("-", src.Account.AccountPackages.Where(ap => ap.Status == AccountPackageStatus.Active).Select(ap => ap.Package.Name))))
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Account.Gender))
            .ForMember(dest => dest.AccountPackages, opt => opt.MapFrom(src => src.Account.AccountPackages))
            .ReverseMap();


        CreateMap<AccountPackage, GetBusinessAccountByIdResponseAccountPackage>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AccountPackageId))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedUtc))
            .ForMember(dest => dest.PackageName, opt => opt.MapFrom(src => src.Package.Name))
            .ReverseMap();
    }
}