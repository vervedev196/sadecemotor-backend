using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.BrandPools.GetByClassifiedAdId;

public class GetBrandPoolByClassifiedAdIdResponseMapping : Profile
{
    public GetBrandPoolByClassifiedAdIdResponseMapping()
    {
        CreateMap<BrandPool, GetBrandPoolByClassifiedAdIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BrandPoolId))
            .ReverseMap();
    }
}