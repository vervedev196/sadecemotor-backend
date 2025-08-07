using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.BrandModels.Create;

public class CreateBrandModelResponseMapping : Profile
{
    public CreateBrandModelResponseMapping()
    {
        CreateMap<BrandModel, CreateBrandModelResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BrandModelId))
            .ReverseMap();
    }
}