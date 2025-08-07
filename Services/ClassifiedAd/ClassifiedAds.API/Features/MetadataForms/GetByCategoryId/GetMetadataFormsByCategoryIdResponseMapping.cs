using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.MetadataForms.GetByCategoryId;

public class GetMetadataFormsByCategoryIdResponseMapping : Profile
{
    public GetMetadataFormsByCategoryIdResponseMapping()
    {
        CreateMap<MetadataForm, GetMetadataFormsByCategoryIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MetadataFormId))
            .ForMember(dest => dest.Suffix, opt => opt.MapFrom(src => src.MetadataType.Suffix))
            .ReverseMap();
    }
}