using AutoMapper;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.Roles;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Roles.GetAll;

public class GetAllRolesRequestHandler(IRoleRepository roleRepository, IMapper mapper) : IRequestHandler<GetAllRolesRequest, Response<List<GetAllRolesResponse>>>
{
    public Task<Response<List<GetAllRolesResponse>>> Handle(GetAllRolesRequest request, CancellationToken cancellationToken)
    {
        var rolesSpecification = new GetAllRolesSpecification();
        var roles = roleRepository.GetAll(rolesSpecification);

        var result = mapper.Map<List<GetAllRolesResponse>>(roles);
        var response = new Response<List<GetAllRolesResponse>>(result);

        return Task.FromResult(response);
    }
}