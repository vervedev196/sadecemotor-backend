using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.Create;

public class CreateClassifiedAdAcceleratePackageResponseMapping : Profile
{
    public CreateClassifiedAdAcceleratePackageResponseMapping()
    {
        CreateMap<ClassifiedAdAcceleratePackage, CreateClassifiedAdAcceleratePackageResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdAcceleratePackageId))
            .ReverseMap();
    }
}