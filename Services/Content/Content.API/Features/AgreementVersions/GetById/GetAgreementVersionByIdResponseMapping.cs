using AutoMapper;
using Content.API.Data.Entities;

namespace Content.API.Features.AgreementVersions.GetById;

public class GetAgreementVersionByIdResponseMapping:Profile
{
    public GetAgreementVersionByIdResponseMapping()
    {
        CreateMap<AgreementVersion, GetAgreementVersionByIdResponse>()
            .ForMember(dest=>dest.Id, opt=>opt.MapFrom(src=>src.AgreementVersionId))
            .ForMember(dest=>dest.AgreementType, opt=>opt.MapFrom(src=>src.Agreement.AgreementType))
            .ForMember(dest=>dest.Title, opt=>opt.MapFrom(src=>src.Agreement.Title))
            .ReverseMap();
    }
}