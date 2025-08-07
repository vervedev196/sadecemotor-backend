using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.BrandModels.GetById;

public class GetBrandModelByIdResponseMapping : Profile
{
    public GetBrandModelByIdResponseMapping()
    {
        CreateMap<BrandModel, GetBrandModelByIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BrandModelId))
            .ReverseMap();
    }
}