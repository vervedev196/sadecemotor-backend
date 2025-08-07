using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.MotorcycleComparisons.GetComparisonBrands;

public class GetComparisonBrandsResponseMapping : Profile
{
    public GetComparisonBrandsResponseMapping()
    {
        CreateMap<Brand, GetComparisonBrandsResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BrandId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}