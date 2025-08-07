using AutoMapper;
using Content.API.Data.Entities;

namespace Content.API.Features.Agreements.Create;

public class CreateAgreementResponseMapping : Profile
{
    public CreateAgreementResponseMapping()
    {
        CreateMap<Agreement, CreateAgreementResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AggrementId))
            .ReverseMap();
    }
}