using AutoMapper;
using Content.API.Data.Entities;

namespace Content.API.Features.AgreementVersions.GetAll;

public class GetAllAgreementVersionsResponseMapping : Profile
{
    public GetAllAgreementVersionsResponseMapping()
    {
        CreateMap<AgreementVersion, GetAllAgreementVersionsResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AgreementVersionId))
            .ReverseMap();
    }
}