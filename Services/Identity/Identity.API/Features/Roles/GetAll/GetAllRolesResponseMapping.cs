using AutoMapper;
using Identity.Data.Relational.Entities;

namespace Identity.API.Features.Roles.GetAll;

public class GetAllRolesResponseMapping : Profile
{
    public GetAllRolesResponseMapping()
    {
        CreateMap<Role, GetAllRolesResponse>().ReverseMap();
    }
}