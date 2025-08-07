using AutoMapper;
using Content.API.Data.Entities;

namespace Content.API.Features.AgreementVersions.GetLastVersionByType;

public class GetAllAgreementsResponseMapping : Profile
{
    public GetAllAgreementsResponseMapping()
    {
        CreateMap<AgreementVersion, GetLastVersionByTypeAgreementVersionResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AgreementVersionId))
            .ForMember(dest => dest.AgreementId, opt => opt.MapFrom(src => src.AgreementId))
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Agreement.Title))
            .ForMember(dest => dest.AgreementType, opt => opt.MapFrom(src => src.Agreement.AgreementType))
            .ReverseMap();
    }
}