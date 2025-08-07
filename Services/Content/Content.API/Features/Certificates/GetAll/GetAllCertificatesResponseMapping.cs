using AutoMapper;
using Content.API.Data.Entities;
using SadeceMotor.Shared.Extensions;

namespace Content.API.Features.Certificates.GetAll;

public class GetAllCertificatesResponseMapping : Profile
{
    public GetAllCertificatesResponseMapping()
    {
        CreateMap<Certificate, GetAllCertificatesResponse>()
            .ForMember(dest => dest.CertificateUrl, opt => opt.MapFrom(src => src.CertificateUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.Course.Title))
            .ReverseMap();
    }
}