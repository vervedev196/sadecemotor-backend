using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.MetadataForms.Create;

public class CreateMetadataFormResponseMapping : Profile
{
    public CreateMetadataFormResponseMapping()
    {
        CreateMap<MetadataForm, CreateMetadataFormResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MetadataFormId))
            .ReverseMap();
    }
}