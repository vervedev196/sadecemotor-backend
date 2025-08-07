using AutoMapper;
using Content.API.Data.Entities;

namespace Content.API.Features.AgreementVersions.Create;

public class CreateAgreementVersionResponseMapping : Profile
{
    public CreateAgreementVersionResponseMapping()
    {
        CreateMap<AgreementVersion, CreateAgreementVersionResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AgreementVersionId))
            .ReverseMap();
    }
}