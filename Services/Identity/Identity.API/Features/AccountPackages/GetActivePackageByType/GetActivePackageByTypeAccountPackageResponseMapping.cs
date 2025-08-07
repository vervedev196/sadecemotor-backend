using AutoMapper;
using Identity.Data.Relational.Entities;

namespace Identity.API.Features.AccountPackages.GetActivePackageByType;

public class GetActivePackageByTypeResponseMapping : Profile
{
    public GetActivePackageByTypeResponseMapping()
    {
        CreateMap<AccountPackage, GetActivePackageByTypeResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AccountPackageId))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Package.Name))
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Package.PackageType))
            .ForMember(dest => dest.RemainingDay, opt => opt.MapFrom(src => src.EndDate.HasValue && src.EndDate > DateTime.UtcNow ? (src.EndDate.Value - DateTime.UtcNow).Days : 0))
            .ReverseMap();
    }
}