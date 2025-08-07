using AutoMapper;
using Identity.Data.Relational.Entities;

namespace Identity.API.Features.CmsManagements.GetAllClaims
{
    public class GetAllClaimsResponseMapping : Profile
    {
        public GetAllClaimsResponseMapping()
        {
            CreateMap<Claim, GetAllClaimsResponse>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClaimId))
                .ReverseMap();
        }
    }
}
