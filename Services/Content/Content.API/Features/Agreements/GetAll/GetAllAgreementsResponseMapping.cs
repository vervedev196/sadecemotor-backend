using AutoMapper;
using Content.API.Data.Entities;

namespace Content.API.Features.Agreements.GetAll;

public class GetAllAgreementsResponseMapping : Profile
{
    public GetAllAgreementsResponseMapping()
    {
        CreateMap<Agreement, GetAllAgreementsResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AggrementId))
            .ReverseMap();
    }
}