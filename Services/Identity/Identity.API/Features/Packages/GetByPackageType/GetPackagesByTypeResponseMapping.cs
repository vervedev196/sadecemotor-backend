using AutoMapper;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Enums;

namespace Identity.API.Features.Packages.GetByPackageType;

public class GetPackagesByTypeResponseMapping : Profile
{
    public GetPackagesByTypeResponseMapping()
    {
        CreateMap<Package, GetPackagesByTypeResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.PackageId))
            .ForMember(dest => dest.MainFeatureName, opt =>
            {
                opt.PreCondition(src =>
                    src.PackageFeatures != null && src.PackageFeatures.Any(w => w.IsMainFeature));
                opt.MapFrom(src =>
                    src.PackageFeatures.FirstOrDefault(f => f.IsMainFeature == true).Name);
            })
            .ForMember(dest => dest.Price, opt =>
            {
                opt.PreCondition(src =>
                    src.PackagePeriodPrices != null &&
                    src.PackagePeriodPrices.Any(w => w.Period == PackagePeriod.Monthly));
                opt.MapFrom(src =>
                    src.PackagePeriodPrices.FirstOrDefault(f => f.Period == PackagePeriod.Monthly).Price);
            })
            .ForMember(dest => dest.MainFeatureQuota, opt =>
            {
                opt.PreCondition(src =>
                    src.PackageFeatures != null && src.PackageFeatures.Any(w => w.IsMainFeature));
                opt.MapFrom(src =>
                    src.PackageFeatures.FirstOrDefault(f => f.IsMainFeature == true).PackageFeatureTypeQuota);
            })
            .ForMember(dest => dest.MainFeatureType, opt =>
            {
                opt.PreCondition(src =>
                    src.PackageFeatures != null && src.PackageFeatures.Any(w => w.IsMainFeature));
                opt.MapFrom(src =>
                    src.PackageFeatures.FirstOrDefault(f => f.IsMainFeature == true).PackageFeatureType);
            })
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.PackageType))
            .ForMember(dest => dest.Period, opt => opt.MapFrom(src => src.PackagePeriodPrices.Select(s => s.Period).ToList()))
            .ReverseMap();
    }
}