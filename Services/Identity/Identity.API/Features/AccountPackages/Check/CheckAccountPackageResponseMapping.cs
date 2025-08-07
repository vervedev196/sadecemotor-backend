using AutoMapper;
using Identity.Data.Relational.Entities;

namespace Identity.API.Features.AccountPackages.Check;

public class CheckAccountPackageResponseMapping : Profile
{
    public CheckAccountPackageResponseMapping()
    {
        CreateMap<AccountPackage, CheckAccountPackageResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AccountPackageId))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Package.Name))
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Package.PackageType))
            .ReverseMap();
    }
}