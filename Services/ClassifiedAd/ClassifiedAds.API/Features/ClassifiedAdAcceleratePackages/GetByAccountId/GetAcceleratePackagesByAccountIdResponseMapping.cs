using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.GetByAccountId;

public class GetAcceleratePackagesByAccountIdResponseMapping : Profile
{
    public GetAcceleratePackagesByAccountIdResponseMapping()
    {
        CreateMap<ClassifiedAdAcceleratePackage, GetAcceleratePackagesByAccountIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdAcceleratePackageId))
            .ForMember(dest => dest.PackageName, opt => opt.MapFrom(src => src.AcceleratePackagePrice.AcceleratePackage.Name))
            .ForMember(dest => dest.PackageStatus, opt => opt.MapFrom(src => src.Status))
            .ForMember(dest => dest.AcceleratePackageId, opt => opt.MapFrom(src => src.AcceleratePackagePrice.AcceleratePackageId))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedUtc))
            .ReverseMap();
    }
}