using AutoMapper;
using Content.API.Data.Entities;
using FluentValidation;

namespace Content.API.Features.AgreementVersions.GetAllDocuments;

public class GetAllAgreementDocumentsResponseMapping : Profile
{
    public GetAllAgreementDocumentsResponseMapping()
    {
        CreateMap<AgreementVersion, GetAllAgreementDocumentsResponse>()
            .ForMember(dest => dest.VersionId, opt => opt.MapFrom(src => src.AgreementVersionId))
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Agreement.Title))
            .ReverseMap();
    }
}