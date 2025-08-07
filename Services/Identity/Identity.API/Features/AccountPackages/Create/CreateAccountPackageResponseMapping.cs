using AutoMapper;
using Identity.Data.Relational.Entities;

namespace Identity.API.Features.AccountPackages.Create;

public class CreateAccountPackageResponseMapping : Profile
{
    public CreateAccountPackageResponseMapping()
    {
        CreateMap<AccountPackage, CreateAccountPackageResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AccountPackageId))
            .ReverseMap();
    }
}